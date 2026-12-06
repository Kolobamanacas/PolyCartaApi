using Microsoft.EntityFrameworkCore;
using PolyCartaApi.Modules.Shared.Configurations.Database;
using PolyCartaApi.Modules.Shared.Configurations.Routing;
using PolyCartaApi.Modules.Shared.Configurations.Settings;
using PolyCartaApi.Modules.Shared.Configurations.Usecases;
using PolyCartaApi.Modules.Shared.Mailing;
using PolyCartaApi.Modules.Shared.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("secrets.json", optional: true, reloadOnChange: false);

builder.Services.AddSettings();

builder.Services.AddDbContext<AppDbContext>(
    (serviceProvider, options) => options
        .UseNpgsql(serviceProvider.GetRequiredService<DatabaseSettings>().PostgreSQL)
        .UseSnakeCaseNamingConvention());

builder.Services.ConfigureHttpJsonOptions(
    (options) =>
    {
        options.SerializerOptions.RespectNullableAnnotations = true;
        options.SerializerOptions.RespectRequiredConstructorParameters = true;
    });

builder.Services.AddSingleton<IEmailSender, ConsoleEmailSender>();
builder.Services.AddUsecases();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapHttpControllers();

app.Run();
