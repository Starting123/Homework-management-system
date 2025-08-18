using System.Text;
using Outlier.Application.Common.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Builder;
using System.Diagnostics;
using Outlier.Application.Common.Constants;
using MassTransit;
// using Outlier.Application.Consumers;

namespace Outlier.Application.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDbContext<TContext>(
        this IServiceCollection services,
        IConfiguration configuration)
        where TContext : DbContext
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        Debug.WriteLine(connectionString);

        services.AddDbContext<TContext>(options =>
        {
            options.UseNpgsql(connectionString)
                   .UseLazyLoadingProxies();
        });

        return services;
    }

    public static IServiceCollection AddIdentityProvider(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        var jwtConfiguration = GetConfiguration<JwtConfiguration>(configuration);

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(AuthenticationSchemes.User, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtConfiguration.User.Issuer,
                    ValidAudience = jwtConfiguration.User.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtConfiguration.User.Secret)),
                };
            })
            .AddJwtBearer(AuthenticationSchemes.Admin, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtConfiguration.Admin.Issuer,
                    ValidAudience = jwtConfiguration.Admin.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtConfiguration.Admin.Secret)),
                };
            });

        services.AddAuthorizationBuilder();

        return services;
    }

    public static IApplicationBuilder UseIdentityProvider(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    private static T GetConfiguration<T>(IConfiguration configuration)
        where T : IServiceConfiguration
    {
        var sectionKey = T.Key;

        return configuration.GetSection(sectionKey)
                            .Get<T>()!;
    }

    // public static IServiceCollection AddMassTransit(
    //     this IServiceCollection services, IConfiguration configuration)
    // {
    //     var rabbitMqConfig = configuration.GetSection(RabbitMQConfiguration.Key).Get<RabbitMQConfiguration>();
    //
    //     services.AddMassTransit(x =>
    //     {
    //         x.AddConsumer<RedeemTripConsumer>(cfg =>
    //         {
    //             cfg.ConcurrentMessageLimit = 1;
    //         });
    //
    //         x.UsingRabbitMq((context, cfg) =>
    //         {
    //             cfg.Host(rabbitMqConfig!.EndPoint, "/", h => {
    //                 h.Username(rabbitMqConfig!.Username);
    //                 h.Password(rabbitMqConfig!.Password);
    //             });
    //
    //             cfg.ConfigureEndpoints(context);
    //
    //             cfg.ConfigureJsonSerializerOptions(opts => {
    //                 opts.AllowOutOfOrderMetadataProperties = true;
    //                 return opts;
    //             });
    //
    //             cfg.ReceiveEndpoint("redeem_trip_queue", ep =>
    //             {
    //                 ep.UseTimeout(t => t.Timeout = TimeSpan.FromSeconds(120));
    //             });
    //         });
    //     });
    //
    //     return services;
    // }
}