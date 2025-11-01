using IpBlocker.BackgroundServices;
using IpBlocker.Interfaces;
using IpBlocker.Models.DTOs.Settings;
using IpBlocker.Repositories;
using IpBlocker.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "IP Blocker", Version = "v1" });
});

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

builder.Services.Configure<LocalTestIPSettings>(
    builder.Configuration.GetSection("LocalTestIP"));

builder.Services.Configure<GeoLocationAPISettings>(
    builder.Configuration.GetSection("GeoLocationAPI"));

builder.Services.AddScoped<IClientIPService, ClientIPService>();
builder.Services.AddSingleton<ICountryService, CountryService>();
builder.Services.AddSingleton<ICountryRepository, CountryRepository>();
builder.Services.AddSingleton<ILogRepository, LogRepository>();
builder.Services.AddSingleton<IGeoLocationService, GeoLocationService>();
builder.Services.AddHostedService<TemporalBlockedCountriesCleanupService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
