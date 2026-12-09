using System.Text.Json.Serialization;
using ApiGateway.Auth;
using ApiGateway.Config;
using ApiGateway.Core;
using ApiGateway.Security;
using ApiGateway.Swagger;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull);

builder.Services.Configure<GatewayOptions>(builder.Configuration.GetSection("Gateway"));
builder.Services.AddHttpClient("gateway", c => c.Timeout = Timeout.InfiniteTimeSpan); // timeout diatur per client di config

// Config store: baca clients/*.json (hot reload). Ganti implementasi ini kalau mau simpan config di database.
builder.Services.AddSingleton<IClientConfigStore, FileClientConfigStore>();

builder.Services.AddSingleton<TemplateRenderer>();
builder.Services.AddSingleton<GatewayEngine>();

// Auth strategy: tambah strategi baru = 1 class (IAuthStrategy) + 1 baris di sini
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<IAuthStrategy, NoneAuth>();
builder.Services.AddSingleton<IAuthStrategy, BasicAuth>();
builder.Services.AddSingleton<IAuthStrategy, ApiKeyHeaderAuth>();
builder.Services.AddSingleton<IAuthStrategy, ApiKeyQueryAuth>();
builder.Services.AddSingleton<IAuthStrategy, StaticBearerAuth>();
builder.Services.AddSingleton<IAuthStrategy, TokenEndpointAuth>();

builder.Services.AddScoped<ApiKeyFilter>();

// Swagger UI (untuk mencoba endpoint dari browser)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Gateway",
        Version = "v1",
        Description = "Gateway general untuk memanggil API vendor. Klik tombol Authorize, isi API key gateway (nilai Gateway__ApiKeys__0), lalu coba endpoint. " +
                      "Gunakan header X-Gateway-DryRun = true untuk hanya melihat request yang akan dikirim, tanpa memanggil vendor."
    });
    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Name = "X-Api-Key",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Description = "API key gateway (isi dari Gateway__ApiKeys__0)."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "ApiKey" } },
            Array.Empty<string>()
        }
    });
    c.OperationFilter<GatewayBodyOperationFilter>();
    c.OperationFilter<VFirstExamplesFilter>();
});

var app = builder.Build();

// Swagger hanya aktif di Development, atau bila Gateway:EnableSwagger = true
var swaggerOn = app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Gateway:EnableSwagger");
if (swaggerOn)
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Gateway v1"));
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();
app.Run();
