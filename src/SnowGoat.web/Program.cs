using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;    
using Scalar.AspNetCore;
using SnowGoat.web.Endpoints;
using SnowGoat.web.Persistence;
using SnowGoat.web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

//Add services for Scalar endpoints
builder.Services.AddOpenApi();

//Add services for authentication
// builder.Services.AddAuthentication().AddJwtBearer();
// builder.Services.AddAuthorization();

// Add services for Entity Framework Core with NeonDB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("NeonDb")));

builder.Services.AddScoped<ResortService>();
builder.Services.AddScoped<LiftDetailsService>();
builder.Services.AddScoped<WeatherConditionsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Map endpoints
app.MapResortEndpoints(); 
app.MapWeatherConditionsEndpoints();
app.MapLiftDetailsEndpoints();

// Map the authentication endpoints
// app.UseAuthentication();
// app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

// Configure OpenAPI endpoints in development environment
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Run();
