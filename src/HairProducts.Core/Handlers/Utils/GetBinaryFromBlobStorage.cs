using System.ComponentModel.DataAnnotations;
using System.Net;
using Azure.Storage.Blobs;
using Codexcite.Common;
using Codexcite.Common.Extensions;
using Codexcite.Common.Model;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HairProducts.Core.Handlers.Utils;

public record GetBinaryFromBlobStorageInput(string ContainerName, string Path);

public record GetBinaryFromBlobStorageOutput(byte[] FileContent, int FileSize)
    : IHasPII<GetBinaryFromBlobStorageOutput>
{
    public GetBinaryFromBlobStorageOutput RedactPII() => this with { FileContent = [] };
}

public record AzureContentStorageOptions : IOptions<AzureContentStorageOptions>
{
    [Required]
    public required string ConnectionString { get; set; }


    public AzureContentStorageOptions Value => this;
}

public interface IGetBinaryFromBlobStorageHandler
    : IHandler<GetBinaryFromBlobStorageInput, GetBinaryFromBlobStorageOutput>;

public static class GetBinaryFromBlobStorageDI
{
    public static IServiceCollection AddGetBinaryFromBlobStorage(
        this IServiceCollection services,
        Action<AzureContentStorageOptions>? configureOptions = null,
        string? configurationSectionName = null,
        string? instanceName = null,
        string? serviceKey = null)
        => services
            .AddService<IGetBinaryFromBlobStorageHandler, GetBinaryFromBlobStorageHandler,
                AzureContentStorageOptions>(
                configureOptions,
                configurationSectionName,
                instanceName,
                serviceKey: serviceKey,
                serviceLifetime: ServiceLifetime.Scoped);
}

internal class GetBinaryFromBlobStorageHandler(
    IOptions<AzureContentStorageOptions> configuredOptions)
    : BaseHandler<GetBinaryFromBlobStorageInput, GetBinaryFromBlobStorageOutput,
            AzureContentStorageOptions>(configuredOptions)
        , IGetBinaryFromBlobStorageHandler
{
    protected override async ValueTask<Result<GetBinaryFromBlobStorageOutput>>
        ExecuteRunAsync(
            GetBinaryFromBlobStorageInput input,
            CancellationToken cancellationToken = default)
    {
        var readContainerClient = new BlobContainerClient(Options.ConnectionString,
                                                          input.ContainerName);
        var readBlobClient = readContainerClient.GetBlobClient(input.Path);

        using var memoryStream = new MemoryStream();
        var response = await readBlobClient.DownloadToAsync(memoryStream, cancellationToken);
        if (response.IsError)
            return new HttpError(response.Status.TryParse<HttpStatusCode>(out var statusCode)
                                     ? statusCode
                                     : null,
                                 message: response.ReasonPhrase);
        var fileContent = memoryStream.ToArray();

        return new GetBinaryFromBlobStorageOutput(fileContent, fileContent.Length);
    }
}
