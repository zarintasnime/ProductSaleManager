using ProductSaleApi.Extensions;
using ProductSaleApi.Middleware;
using ProductSaleApi.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddPersistence(builder.Configuration)
    .AddApplicationServices(builder.Configuration)
    .AddApiBehaviour()
    .AddCorsPolicy(builder.Configuration)
    .AddSwaggerDocumentation();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Product & Sale API v1");
        options.DocumentTitle = "Product & Sale API";
    });
}

// Serves uploaded product images from wwwroot/Pictures.
app.UseStaticFiles();

app.UseCors(ClientCorsOptions.PolicyName);

app.MapControllers();

await app.ApplyMigrationsAsync();

await app.RunAsync();
