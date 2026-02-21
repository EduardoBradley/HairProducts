using Codexcite.Blazor.Extensions;
using Codexcite.Blazor.Server.Auth;
using Codexcite.Blazor.Server.Services;
using Codexcite.Blazor.Services;
using Codexcite.Common.ApiCall;
using Codexcite.Common.Audit;
using Codexcite.Common.Extensions;
using Codexcite.Common.Json;
using Codexcite.Common.Time;
using Codexcite.Cosmos.Services;
using FluentValidation;
using MassTransit;
using MassTransit.NewIdProviders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Logging;
using Newtonsoft.Json;
using Serilog;
using System.Globalization;
using HairProducts.Core;
using HairProducts.Core.Entities.Identity;
using HairProducts.Core.Interfaces;
using HairProducts.Infra;
using HairProducts.Infra.Data;
using HairProducts.Web.Components;
using HairProducts.Web.Configuration;

Log.Logger = new LoggerConfiguration()
             .WriteTo.Console()
             .CreateBootstrapLogger();
Log.Information("Starting up");

try
{
  CultureInfo.DefaultThreadCurrentCulture = Constants.CultureInfoMX;
  CultureInfo.DefaultThreadCurrentUICulture = Constants.CultureInfoMX;
  ValidatorOptions.Global.LanguageManager.Culture = Constants.CultureInfoMX;

  JsonConvert.DefaultSettings = () => Presets.DefaultJsonSerializerSettings;
  NewId.SetProcessIdProvider(new CurrentProcessIdProvider());

  var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);
  Log.Logger = builder.BuildDefaultSerilogLogger();
  builder.Services.AddLogging(lb => lb.AddSerilog());

  bool isProduction = builder.Environment.IsProduction();

  if (isProduction)
    builder.Services.AddApplicationInsightsTelemetry(options =>
    {
      //options.EnableAzureInstanceMetadataTelemetryModule = false;
      options.EnableHeartbeat = isProduction;
      options.EnableAppServicesHeartbeatTelemetryModule = isProduction;
      options.EnableQuickPulseMetricStream = isProduction;
      options.EnablePerformanceCounterCollectionModule = isProduction;
      options.EnableEventCounterCollectionModule = isProduction;
      options.EnableAzureInstanceMetadataTelemetryModule = isProduction;
      options.EnableDiagnosticsTelemetryModule = isProduction;
      options.EnableActiveTelemetryConfigurationSetup = true;

    }
  // fixes "AI: TelemetryChannel found a telemetry item without an InstrumentationKey. This is a required field and must be set in either your config file or at application startup."
  );

  // Add services to the container.
  builder.Services.AddRazorComponents()
         .AddInteractiveServerComponents()
         .AddHubOptions(options => options.MaximumReceiveMessageSize = 256 * 1024)
  .AddInteractiveWebAssemblyComponents();

  //builder.Services.AddAllGenericServices(typeof(UnitMeasureModelValidator).Assembly, typeof(IValidator<>), ServiceLifetime.Transient);

  builder.Services.AddUserTimeService();

  builder.Services.AddCosmosConnectionProvider()
     .AddIdentifiedCosmosContainerOptions(Constants.Audit)
     .AddIdentifiedCosmosContainerFactory();

  builder.Services.AddMemoryCache();

  builder.Services.AddCosmosAuditService();
  builder.Services.AddHttpContextAccessor();
  builder.Services.AddService<IHandlerAuditService, HttpContextHandlerAuditService>();

  builder.Services.AddHttpClientService();

  builder.Services.AddCoreToProject(builder.Configuration);
  builder.Services.AddInfraToProject(builder.Configuration);

  #region Auth
  builder.Services.AddCascadingAuthenticationState();
  // builder.Services.AddScoped<IdentityUserAccessor>();
  // builder.Services.AddScoped<IdentityRedirectManager>();
  builder.Services.AddScoped<AuthenticationStateProvider, PersistingRevalidatingAuthenticationStateProvider>();

  builder.Services.AddAuthentication(options =>
  {
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
  })
  .AddIdentityCookies();

  builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
      .AddRoles<IdentityRole>()
      .AddEntityFrameworkStores<DataBaseContext>()
      .AddSignInManager()
      .AddDefaultTokenProviders();

  builder.Services.AddAuthorization();

  builder.Services.AddAuthStatePrincipalService();
  builder.Services.AddHttpContextPrincipalService();

  builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, BlazorAuthorizationMiddlewareResultHandler>();

  builder.Services.AddSingleton<BaseUrlProvider>();
  builder.Services.AddScoped<HostingEnvironmentService>();

  #endregion

  //BORRAR
  builder.Services.AddDatabaseDeveloperPageExceptionFilter();

  var app = builder.Build();

  app.UseHttpContextPrincipalService();

  // Configure the HTTP request pipeline.
  if (app.Environment.IsDevelopment())
  {
    IdentityModelEventSource.ShowPII = true;
    IdentityModelEventSource.LogCompleteSecurityArtifact = true;

    app.UseWebAssemblyDebugging();
  }
  else
  {
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
  }

  //Seed
  using var scope = app.Services.CreateScope();
  // await ContextSeed.SeedCatalogUnitMeasure(scope.ServiceProvider.GetRequiredService<IAsyncRepository<UnitMeasure>>());


  app.UseHttpsRedirection();
  app.UseForwardedHeaders();

  app.UseAuthentication();
  app.UseAuthorization();

  app.MapStaticAssets();
  app.UseAntiforgery();

  app.MapRazorComponents<App>()
     .AddInteractiveServerRenderMode();

  // Add additional endpoints required by the Identity /Account Razor components.
  // app.MapAdditionalIdentityEndpoints();

  await app.RunAsync();
}
catch (Exception ex)
{
  Log.Fatal(ex, "Unhandled exception");
}
finally
{
  Log.Information("Shut down complete");
  Log.CloseAndFlush();
}
