using Application;
using Functions.Extensions;
using Functions.Infrastructure;
using Infrastructure;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication(worker =>
    {
        worker.UseJwtAuthentication();
        worker.UseRequestContextLogging();
        worker.UseExceptionHandler();
    })
    .ConfigureServices((context, services) =>
    {
        services.AddApplication();
        services.AddInfrastructure(context.Configuration);

        services.Configure<JsonOptions>(options =>
        {
            options.SerializerOptions.PropertyNameCaseInsensitive = true;
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

        var protectedFunctions = ProtectedFunctionsScanner.ScanProtectedFunctions();
        services.AddSingleton(protectedFunctions);
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
    })
    .Build();

host.Run();