using Azure.Storage.Blobs;
using Codexcite.Common;
using Codexcite.Common.Extensions;
using Codexcite.Common.Model;
using Codexcite.Common.Time;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HairProducts.Core.Handlers.Utils;

public record UploadStreamToBlobStorageInput(
	Stream FileStream,
	string[] FolderPathSegments,
	string? FileName = null,
	string? FileExt = "png",
	string? ContainerName = null,
	Func<int, Task>? ProgressCallback = null,
	bool ApplyUniqueName = true);

public record UploadStreamToBlobStorageOutput(string FilePath, string ContainerName);

public interface IUploadStreamToBlobStorageHandler
	: IHandler<UploadStreamToBlobStorageInput, UploadStreamToBlobStorageOutput>
{
}

public static class UploadStreamToBlobStorageDI
{
	public static IServiceCollection AddUploadStreamToBlobStorage(
		this IServiceCollection services,
		Action<AzureContentStorageOptions>? configureOptions = null,
		string? configurationSectionName = null,
		string? instanceName = null,
		string? serviceKey = null)
		=> services
			.AddService<IUploadStreamToBlobStorageHandler, UploadStreamToBlobStorageHandler,
				AzureContentStorageOptions>(
				configureOptions,
				configurationSectionName,
				instanceName,
				serviceKey: serviceKey,
				serviceLifetime: ServiceLifetime.Scoped);
}

internal class UploadStreamToBlobStorageHandler(
	IOptions<AzureContentStorageOptions> options,
	ITimeService timeService)
	: BaseHandler<UploadStreamToBlobStorageInput, UploadStreamToBlobStorageOutput,
			AzureContentStorageOptions>(options)
		, IUploadStreamToBlobStorageHandler
{
	protected override async ValueTask<Result<UploadStreamToBlobStorageOutput>> ExecuteRunAsync(
		UploadStreamToBlobStorageInput input,
		CancellationToken cancellationToken = default)
	{
		var containerName = input.ContainerName;
		var writeContainerClient = new BlobContainerClient(Options.ConnectionString, containerName);

		var path = input.FolderPathSegments
		                .Select(x => x.EscapeDataString())
		                .ToArray()
		                .JoinIfNotEmpty("/");

		var id = Guid.NewGuid();
		var now = timeService.UtcDateTimeNow;

		var blobPath = input.ApplyUniqueName
			? $"{path}/{now.Ticks}-{input.FileName?.EscapeDataString()}-{id}.{input.FileExt}"
			: $"{path}/{input.FileName?.EscapeDataString()}.{input.FileExt}";

		var writeBlobClient = writeContainerClient.GetBlobClient(blobPath);
		await using var writeStream = await writeBlobClient.OpenWriteAsync(overwrite: true,
		                                                                   cancellationToken: cancellationToken);

		var bytesRead = 0;
		var totalRead = 0;
		var buffer = new byte[1024 * 10];

		while ((bytesRead = await input.FileStream.ReadAsync(buffer, cancellationToken)) != 0)
		{
			totalRead += bytesRead;
			await writeStream.WriteAsync(buffer,
			                             offset: 0,
			                             bytesRead,
			                             cancellationToken);
			if (input.ProgressCallback != null)
				await input.ProgressCallback(totalRead);
		}

		//await writeContainerClient.UploadBlobAsync(blobPath, input.FileStream, cancellationToken);

		return new UploadStreamToBlobStorageOutput(blobPath, containerName);
	}
}
