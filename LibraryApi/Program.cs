using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using GabrielasLibrary.DatabaseLibrary;
using GabrielasLibrary.Extensions;
using LibraryApi.DIExtensions;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

string connString = string.Empty;

var vaultUri = new Uri("https://librarydbapi.vault.azure.net/");
var cred = new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    ExcludeAzureCliCredential = true
});

var client = new SecretClient(vaultUri, cred);

connString = client.GetSecret("LibraryApiConnection").Value.Value;

builder.Services.AddDbContext<LibraryDB>(options =>
    options.UseSqlServer(connString, sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null).CommandTimeout(120)));

builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("ViteDev", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
    );
});


builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "LibraryApi",
        Version = "v1",
        Description = "API for Gabriela's Library"
    });
});

//IServiceCollection
builder.Services.LibraryApiRegistrations();
builder.Services.LibraryRegistrations();

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor
});
app.UseExceptionHandler();

var enableSwagger = builder.Configuration.GetValue<bool>("Swagger:Enabled", true);
if (app.Environment.IsDevelopment() || enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("ViteDev");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapControllers();

app.Run();
