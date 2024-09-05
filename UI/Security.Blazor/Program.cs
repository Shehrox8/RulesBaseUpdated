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

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    EnvironmentName = Environments.Development
});

var env = builder.Environment;

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-CA");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-CA");


var connectionString = builder.Configuration.GetConnectionString("PostgresDbString")
    ?? throw new InvalidOperationException("Connection string 'PostgresDbString' not found.");

builder.Services.AddDbContext<SecurityDBContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddServerSideBlazor()
        .AddCircuitOptions(options =>
        {
            if (env.IsDevelopment())
            {
                options.DetailedErrors = true;
            }
        });

builder.Services.AddRazorPages();

builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/octet-stream" });
});

builder.Services.AddSyncfusionBlazor();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
           .AddCookie();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthorizationCore();
builder.Services.AddHttpContextAccessor();
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddSecurityDalEfCore();
builder.Services.AddSecurityObjectFactories();
builder.Services.AddSecurityViewModels();

builder.Services.AddCsla();
builder.Services.AddControllers().AddJsonOptions(x =>
    x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddCors();

builder.Services.AddCsla(cfg => cfg
  .AddAspNetCore()
  .AddServerSideBlazor());

var app = builder.Build();

if (env.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NGaF5cXmtCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdgWH1cdXRRRGZYVkV3XUQ=");

app.UseResponseCompression();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Add UseSession before UseAuthorization
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapFallbackToPage("/_HostSecurity");

app.UseCsla();
app.UseCors();

app.Run();
