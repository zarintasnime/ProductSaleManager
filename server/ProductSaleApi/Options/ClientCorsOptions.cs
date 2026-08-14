namespace ProductSaleApi.Options;

/// <summary>Bound from the <c>Cors</c> section of appsettings.json.</summary>
public sealed class ClientCorsOptions
{
    public const string SectionName = "Cors";

    public const string PolicyName = "SpaClient";

    /// <summary>Origins allowed to call the API. Defaults to the Angular dev server.</summary>
    public string[] AllowedOrigins { get; set; } = { "http://localhost:4200" };
}
