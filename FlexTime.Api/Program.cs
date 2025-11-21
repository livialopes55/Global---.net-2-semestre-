using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using FlexTime.Api.Data;
using FlexTime.Api.Services;
using Microsoft.EntityFrameworkCore;
using Oracle.EntityFrameworkCore; // <- importante para UseOracle

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------
// Database (Oracle)
// -----------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("DefaultConnection")));

// -----------------------------------------
// Services
// -----------------------------------------
builder.Services.AddScoped<RelatorioProdutividadeService>();

// -----------------------------------------
// Controllers + Swagger
// -----------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// -----------------------------------------
// Versionamento da API
// -----------------------------------------
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// -----------------------------------------
// HealthCheck básico
// -----------------------------------------
builder.Services.AddHealthChecks();

var app = builder.Build();

// -----------------------------------------
// Swagger SEMPRE habilitado
// -----------------------------------------
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

    foreach (var description in provider.ApiVersionDescriptions)
    {
        options.SwaggerEndpoint(
            $"/swagger/{description.GroupName}/swagger.json",
            $"FlexTime API {description.GroupName.ToUpperInvariant()}"
        );
    }
});

// -----------------------------------------
// Pipeline e endpoints
// -----------------------------------------
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

// Endpoint raiz só pra teste rápido no navegador
app.MapGet("/", () => Results.Ok("FlexTime API rodando"));

app.Run();
