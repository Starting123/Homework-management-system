using System.Text.Json.Serialization;
using Outlier.Application.Infrastructure;
using FluentValidation;
using FluentValidation.AspNetCore;
using Outlier.Application.Common.Configurations;
using Microsoft.AspNetCore.HttpOverrides;
using Outlier.Application.Entities;
using System.Globalization;
using Microsoft.Extensions.FileProviders;
using Outlier.Application.Middlewares;
using Outlier.Application.Common.Extensions;
using Microsoft.Extensions.Caching.Memory;
using Hangfire;
using Hangfire.PostgreSql;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var environment = builder.Environment;
var configuration = builder.Configuration;
var applicationAssembly = typeof(AuditInfo).Assembly;
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

services.AddRouting(opt => opt.LowercaseUrls = true);

services.AddHttpContextAccessor();

services.AddValidatorsFromAssembly(applicationAssembly);

services.AddFluentValidationAutoValidation();

services.AddHangfireServer();

services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(applicationAssembly);
});

services.AddDbContext<OutlierDbContext>(configuration);

services.AddIdentityProvider(configuration);

services.ConfigureApplicationCookie(options =>
{
    var clientConfiguration = GetConfiguration<ClientConfiguration>(configuration)!;

    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.Domain = clientConfiguration.Domain;
});

services.AddHangfire(config =>
{
    config.UseSimpleAssemblyNameTypeSerializer();
    config.UseRecommendedSerializerSettings();
    config.UsePostgreSqlStorage(options =>
        options.UseNpgsqlConnection(configuration.GetConnectionString("DefaultConnection")));
});

builder.Services.Configure<ClientConfiguration>(configuration.GetSection(ClientConfiguration.Key));

builder.Services.Configure<JwtConfiguration>(builder.Configuration.GetSection(JwtConfiguration.Key));

builder.Services.Configure<SmsConfiguration>(configuration.GetSection(SmsConfiguration.Key));

builder.Services.Configure<LineConfiguration>(configuration.GetSection(LineConfiguration.Key));

// builder.Services.Configure<RabbitMQConfiguration>(configuration.GetSection(RabbitMQConfiguration.Key));

builder.Services.AddTransient<ErrorHandlingMiddleware>();

// builder.Services.AddMassTransit(configuration);

builder.Services.AddMemoryCache();

var app = builder.Build();

await app.ApplyMigrationsAsync<OutlierDbContext>();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedProto,
});

CultureInfo culture = new CultureInfo("th-TH");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;


// Configure the HTTP request pipeline.
if (environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(config =>
{
    config.AllowAnyHeader();
    config.AllowAnyMethod();
    config.AllowAnyOrigin();
});

var receiptPath =
    System.IO.Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "files/receipt");

if (!Directory.Exists(receiptPath))
{
    Directory.CreateDirectory(receiptPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(receiptPath),
    RequestPath = "/receipt",
});

var rewardPath =
    System.IO.Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "files/reward");

if (!Directory.Exists(rewardPath))
{
    Directory.CreateDirectory(rewardPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(rewardPath),
    RequestPath = "/reward",
});

var cardPath =
    System.IO.Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "files/reward/card");

if (!Directory.Exists(cardPath))
{
    Directory.CreateDirectory(cardPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(cardPath),
    RequestPath = "/reward/card",
});

app.UseIdentityProvider();

app.UseHttpsRedirection();

app.UseCors(config =>
{
    config.AllowAnyHeader();
    config.AllowAnyMethod();
    config.AllowAnyOrigin();
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseHangfireDashboard("/hangfire");

app.UseMiddleware<ErrorHandlingMiddleware>();

await app.RunAsync();

static T GetConfiguration<T>(IConfiguration configuration)
    where T : IServiceConfiguration
{
    var sectionKey = T.Key;

    return configuration.GetSection(sectionKey)
                        .Get<T>()!;
}