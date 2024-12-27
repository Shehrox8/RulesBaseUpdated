using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Syncfusion.Blazor;
using Microsoft.AspNetCore.Authentication.Cookies;
using Csla.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Rule.Library.Configuration;
using Rule.DalEfCore.Configuration;
using Blazored.SessionStorage;
using Microsoft.AspNetCore.ResponseCompression;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Builder;
using Rule.DalEfCore;
using Csla;
using Rule.Blazor.Pages;
using System.Globalization;
using Rule.Dal;
using Google.Api;
using Microsoft.Extensions.DependencyInjection;
using Rule.Blazor.Data;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    EnvironmentName = Environments.Development
});

// Set culture
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-CA");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-CA");

// Connection string
var connectionString = builder.Configuration.GetConnectionString("PostgresDbString")
    ?? throw new InvalidOperationException("Connection string 'PostgresDbString' not found.");

builder.Services.AddHttpContextAccessor(); // IHttpContextAccessor registered once.
// Configure services
builder.Services.AddDbContext<SecurityDBContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options =>
    {
        if (builder.Environment.IsDevelopment())
        {
            options.DetailedErrors = true;
        }
    });

builder.Services.AddRazorPages();

builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/octet-stream" });
});

builder.Services.AddSyncfusionBlazor();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie();


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS cookies for production
});

builder.Services.AddAuthorizationCore();
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddSecurityDalEfCore();
builder.Services.AddSecurityObjectFactories();
builder.Services.AddSecurityViewModels();


//builder.Services.AddScoped<UserScopeService>();
StateManagementService.WebServer = builder.Configuration["WebServer"];
StateManagementService._storageType = builder.Configuration["StorageType"];
builder.Services.AddScoped<StateManagementService>();
//builder.Services.AddSingleton<SessionService>();

builder.Services.AddCsla(cfg => cfg
    .AddAspNetCore()
    .AddServerSideBlazor());

builder.Services.AddControllers().AddJsonOptions(x =>
    x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Build app
var app = builder.Build();

// Configure middleware
if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Register Syncfusion license
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(
    "Mgo+DSMBPh8sVXJzS0d+WFlPd11dXmJWd1p/THNYflR1fV9DaUwxOX1dQl9nSH9SdUVmWHZecHVUQmk=;Mgo+DSMBMAY9C3t2UlhhQlVMfV5AQmBIYVp/TGpJfl96cVxMZVVBJAtUQF1hTX9Sd0ZjXH5XcHRURWBa;MzU3NTE0OUAzMjM3MmUzMDJlMzBGaWtFVGl0ZTRGdW1pOGVJMENDc3J5cER2ZDZPdFkwcFJXa1ZiQnkvaU13PQ==;MzU3NTE1MEAzMjM3MmUzMDJlMzBPTlQ0ZUtkdFliZWQreUxTUnNkc24wdzlzN0FrRFlsd1RlSSt0WXd0c1NBPQ==");

app.UseResponseCompression();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowAll");

app.MapBlazorHub();
app.MapFallbackToPage("/_HostSecurity");

app.UseCsla();
app.Run();
