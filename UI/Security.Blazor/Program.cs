using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Syncfusion.Blazor;
//using Security.Ui.Blazor.Components;
//using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Authentication.Cookies;
using Csla.Configuration;
//using Csla.Blazor.Client.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
//using Rule.Dal;//.Admin.Security;
//using Rule.DalEfCore;//.Admin.Security;
using Rule.Library.Configuration;
using Rule.DalEfCore.Configuration;


using Blazored.SessionStorage;
//using Security.Ui.Blazor.EmailServices;

using Microsoft.AspNetCore.ResponseCompression;
//using Security.Ui.Blazor.Hubs;
using System.Text.Json.Serialization;
//using Security.Ui.Blazor.Pages.Models;
//using NETCore.MailKit.Core;
using Microsoft.AspNetCore.Components.Authorization;

using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerUI;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Builder;
using Rule.DalEfCore;
using Csla;
using Rule.Blazor.Pages;
//using Rule.Blazor.Models;


using System.Globalization;
using Rule.Dal;


//var builder = WebApplication.CreateBuilder(args);
// Set the default culture explicitly to Canadian English (en-CA)
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-CA");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-CA");
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    EnvironmentName = Environments.Development
});
// Add services to the container MySQL database
//var MySQLDbConnection = builder.Configuration.GetConnectionString("MySQLDbString") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
//builder.Services.AddDbContext<SecurityDBContext>(options =>
//  options.UseMySQL(MySQLDbConnection));

// Add services to the container Postgress database

var AdminSchema = builder.Configuration["GlobalVariable:Admin_Schema"];
var TargetSchema = builder.Configuration["GlobalVariable:Target_Schema"];

Rule.DalEfCore.GlobalVariable.Default_Schema = AdminSchema;
Rule.DalEfCore.GlobalVariable.Target_Schema = TargetSchema;



var connectionString = builder.Configuration.GetConnectionString("PostgresDbString") ?? throw new InvalidOperationException("Connection string 'PostgresDbString' not found.");

// Configure services
builder.Services.AddDbContext<SecurityDBContext>(options => options.UseSqlServer(connectionString));


// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();


//builder.Services.AddSingleton<ClsAzanApi>();


builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/octet-stream" });
});

//builder.Services.AddSingleton<DialogService>();
builder.Services.AddSyncfusionBlazor(options => { //options.IgnoreScriptIsolation = true; 
});
//builder.Services.AddSweetAlert2();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
           .AddCookie();


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    // Apply token-based authentication globally
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                new string[] {}
            }
        });



});


//builder.Services.AddSingleton<PersistentAuthenticationStateProvider>();

//builder.Services.AddSingleton<AuthenticationStateProvider, PersistentAuthenticationStateProvider>();

//builder.Services.AddScoped<CslaAuthenticationStateProvider>();
//builder.Services.AddScoped<IAuthenticationStateProvider>(provider=>
//provider.GetRequiredService(CslaAuthenticationStateProvider));

//builder.Services.AddScoped<AuthenticationToken>();
/*

builder.Services.AddAuthentication("Identity.Application").AddCookie();
builder.Services.ConfigureApplicationCookie(options => { });

builder.Services.ConfigureApplicationCookie(ops => { 
    ops.ExpireTimeSpan = TimeSpan.FromMinutes(20);
ops.SlidingExpiration = true;
});
builder.Services.AddDistributedMemoryCache();*/
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});




builder.Services.AddAuthentication();

builder.Services.AddAuthorizationCore();
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
//builder.Services.AddScoped<CslaUserService>();
//builder.Services.AddCsla().WithBlazorServerSupport();

builder.Services.AddBlazoredSessionStorage();
//builder.Services.AddTransient< IRoleDal, RoleDal>();

//
builder.Services.AddSecurityDalEfCore();


// Register business object factories
builder.Services.AddSecurityObjectFactories();

// Register our ViewModels
builder.Services.AddSecurityViewModels();


builder.Services.AddCsla();
builder.Services.AddControllers().AddJsonOptions(x =>
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddCors();

// Add CSLA as an available service
builder.Services.AddCsla(cfg => cfg
  .AddAspNetCore()
  .AddServerSideBlazor()
);

//add services
//builder.Services.AddSingleton<UploadHandler>();



/*
builder.Services.AddControllersWithViews()
    .AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
)*/
/*
builder.Services.AddDbContext<Rule.DalEfCore.DiabetesSystemDBContext>(options =>
{
    options.UseMySQL(builder.Configuration.GetConnectionString("DiabetesMgmtDb"));
    
}, ServiceLifetime.Transient);*/


//builder.Services.AddScoped<SampleService>();

var app = builder.Build();


//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo+DSMBaFt/QHJqVVhjWlpFdEBBXHxAd1p/VWJYdVt5flBPcDwsT3RfQF9jQX5bd0ZgW39bdHFRQw==;NjkzMjQyQDMyMzAyZTMyMmUzMFpSb1MzN01FL0tSTGZGTGNzMnBLanJhdHBQSjBhcjNURFpxeVhEK3VaaDA9;Mgo+DSMBMAY9C3t2VVhiQlFadVlJXGFWfVJpTGpQdk5xdV9DaVZUTWY/P1ZhSXxRdk1jUX5dc3ZVQ2RVVUE=;NjkzMjQ0QDMyMzAyZTMyMmUzMFhRNmNyNnYvSEJxZXJyQWZKM245WlhLcnl5ZXFEWHpvdUREcVhSY1lSdUk9;NjkzMjQ1QDMyMzAyZTMyMmUzMFpSb1MzN01FL0tSTGZGTGNzMnBLanJhdHBQSjBhcjNURFpxeVhEK3VaaDA9");
//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo+DSMBaFt/QHRqVVhjVFpFdEBBXHxAd1p/VWJYdVt5flBPcDwsT3RfQF9iS3xRdkZjW39ecHFTQw==;Mgo+DSMBPh8sVXJ0S0J+XE9HflRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3xSdEdhWXxecnRVRmdfVA==;ORg4AjUWIQA/Gnt2VVhkQlFadVdJXGFWfVJpTGpQdk5xdV9DaVZUTWY/P1ZhSXxRd0dhW39dcHZVRmBVUUE=;Nzk1MzMxQDMyMzAyZTM0MmUzMGJMSlc0N092czdwOWp5dXk3cVRQdDVWKzBaY1NVWUpXWFBHYXMxY3I2a2c9;Nzk1MzMyQDMyMzAyZTM0MmUzMEdTMEh2YndoZmtLZlNGYk9ZV3F2VWpxc2xVeWQ4Umc4NTFPN0VyWGhvcUU9;NRAiBiAaIQQuGjN/V0Z+WE9EaFxKVmJLYVB3WmpQdldgdVRMZVVbQX9PIiBoS35RdERhW31ec3RXRmBeU0Vz;Nzk1MzM0QDMyMzAyZTM0MmUzMGVJTU5pZDIwYkoybHk5NjVMYVBTWmszcS9vcXhhdFJ5UU5PMzBEdmhLN0k9;Nzk1MzM1QDMyMzAyZTM0MmUzMGRWU3JnWlU5YUt6dHZxMzhpVktHVnRWeEoxNmpZVGU4bkpnRkFDRVhOZDg9;Mgo+DSMBMAY9C3t2VVhkQlFadVdJXGFWfVJpTGpQdk5xdV9DaVZUTWY/P1ZhSXxRd0dhW39dcHZVRmNZVEE=;Nzk1MzM3QDMyMzAyZTM0MmUzMG80V05xMkxDaXh0aGgxVFc5amJGOWFKNFgrUmtQcDFtOWMxMjlkREpSU1U9;Nzk1MzM4QDMyMzAyZTM0MmUzMFYwZ0JyQ0YzZEQ5NlhZUFdRK0NoRGx5VTNiZjg5THY2QUsreUJKeTlFdjg9;Nzk1MzM5QDMyMzAyZTM0MmUzMGVJTU5pZDIwYkoybHk5NjVMYVBTWmszcS9vcXhhdFJ5UU5PMzBEdmhLN0k9");
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NGaF5cXmtCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdgWH1cdXRRRGZYVkV3XUQ=");
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
});

app.UseResponseCompression();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//   app.UseExceptionHandler("/Error");
// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//   app.UseHsts();
//}
//else
//{
app.UseDeveloperExceptionPage();
//}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllers();
//    endpoints.MapBlazorHub();
//    //app.MapHub<ChatHub>("/chathub");
//    endpoints.MapFallbackToPage("/_Host");
//});
app.MapBlazorHub();
app.MapFallbackToPage("/_HostSecurity");

//Security.Ui.Blazor.App.IsServerSide = true;
//App.IsServerSide = true;

app.UseCsla();
app.UseCors();
/*app.UseCsla(c => c
  .DataPortal()
    .DefaultProxy(typeof(Csla.DataPortalClient.HttpProxy), "http://localhost:8050/api/dataportal/"));
*/
app.Run();









//using Csla.Configuration;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Csla.Blazor.Client.Authentication;

//namespace Security.Ui.Blazor
//{
//    public class Startup
//    {
//        public Startup(IConfiguration configuration)
//        {
//            Configuration = configuration;
//        }

//        public IConfiguration Configuration { get; }

//        // This method gets called by the runtime. Use this method to add services to the container.
//        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
//        public void ConfigureServices(IServiceCollection services)
//        {
//            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//              .AddCookie();
//            services.AddRazorPages();
//            services.AddServerSideBlazor();
//            services.AddHttpContextAccessor();
//            services.AddCsla().WithBlazorServerSupport();


//            services.AddSingleton<CslaUserService>();

//        }

//        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
//        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
//        {
//            if (env.IsDevelopment())
//            {
//                app.UseDeveloperExceptionPage();
//            }
//            else
//            {
//                app.UseExceptionHandler("/Error");
//                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//                app.UseHsts();
//            }

//            app.UseHttpsRedirection();
//            app.UseStaticFiles();

//            app.UseRouting();

//            app.UseAuthentication();
//            app.UseAuthorization();

//            app.UseEndpoints(endpoints =>
//            {
//                endpoints.MapControllers();
//                endpoints.MapBlazorHub();
//                endpoints.MapFallbackToPage("/_Host");
//            });

//            App.IsServerSide = true;



//            //// use in-proc data portal
//            //app.UseCsla();
//            //ConfigurationManager.AppSettings["DalManagerType"] =
//            //  "Rule.DalMock.DalManager,Rule.DalMock";

//            // use remote data portal server
//            app.UseCsla(c => c
//              .DataPortal()
//                .DefaultProxy(typeof(Csla.DataPortalClient.HttpProxy), "http://localhost:8050/api/dataportal/"));

//        }
//    }
//}
//// .DefaultProxy(typeof(Csla.DataPortalClient.HttpProxy), "http://diabetessystem.somee.com/api/dataportal/"));