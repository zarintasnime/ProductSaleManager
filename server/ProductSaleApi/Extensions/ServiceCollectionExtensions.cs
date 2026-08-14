using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ProductSaleApi.Contracts;
using ProductSaleApi.Mapping;
using ProductSaleApi.Options;
using ProductSaleApi.Persistence;
using ProductSaleApi.Services;

namespace ProductSaleApi.Extensions;

/// <summary>
/// Keeps Program.cs to a readable dozen lines by grouping registrations by concern.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' was not found in configuration.");

        services.AddDbContext<ProductDbContext>(options => options.UseSqlServer(connectionString));

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<FileStorageOptions>(configuration.GetSection(FileStorageOptions.SectionName));
        services.Configure<ClientCorsOptions>(configuration.GetSection(ClientCorsOptions.SectionName));

        services.AddHttpContextAccessor();

        services.AddScoped<IImageUrlResolver, ImageUrlResolver>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<ProductMapper>();
        services.AddScoped<IProductService, ProductService>();

        return services;
    }

    public static IServiceCollection AddApiBehaviour(this IServiceCollection services)
    {
        services.AddControllers();

        // Model-binding failures should use the same envelope as everything else.
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(entry => entry.Value is not null && entry.Value.Errors.Count > 0)
                    .ToDictionary(
                        entry => entry.Key,
                        entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

                var payload = new ApiErrorResponse
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed",
                    Message = "One or more fields are invalid.",
                    Errors = errors,
                    TraceId = context.HttpContext.TraceIdentifier
                };

                return new BadRequestObjectResult(payload);
            };
        });

        return services;
    }

    public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
    {
        var corsOptions = configuration
            .GetSection(ClientCorsOptions.SectionName)
            .Get<ClientCorsOptions>() ?? new ClientCorsOptions();

        services.AddCors(options =>
        {
            options.AddPolicy(ClientCorsOptions.PolicyName, policy => policy
                .WithOrigins(corsOptions.AllowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod());
        });

        return services;
    }

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Product & Sale API",
                Version = "v1",
                Description = "REST API for managing a product catalogue, its sale history and product images."
            });
        });

        return services;
    }
}
