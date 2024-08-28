/*using Microsoft.EntityFrameworkCore;
using Security.Configuration;
using Security.DalEfCore;
using Security.Library;
using Security.Library;
using Security.Library;
using Security.Library.Admin;


//using Microsoft.Extensions.DependencyInjection

var builder = WebApplication.CreateBuilder(args);

// Add services to the container Postgress database
var connectionString = builder.Configuration.GetConnectionString("PostgresDbString") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<SecurityDBContext>(options =>
    options.UseNpgsql(connectionString));
// Add services to the container.


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSecurityViewModels();
builder.Services.AddSecurityDalEfCore();
builder.Services.AddHttpContextAccessor();
builder.Services.AddObjectFactories();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();*/
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
//using Syncfusion.Blazor;
//using Security.Ui.Blazor.Components;
//using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Authentication.Cookies;
using Csla.Configuration;
//using Csla.Blazor.Client.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
//using DiabetesManagementSystem.Dal;//.Admin.Security;
//using DiabetesManagementSystem.DalEfCore;//.Admin.Security;
using Security.DalEfCore.Configuration;
using Security.Library.Configuration;


//using Blazored.SessionStorage;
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
using Security.DalEfCore;
using Csla;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container MySQL database
//var MySQLDbConnection = builder.Configuration.GetConnectionString("MySQLDbString") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
//builder.Services.AddDbContext<SecurityDBContext>(options =>
//  options.UseMySQL(MySQLDbConnection));
var AdminSchema = builder.Configuration["GlobalVariable:Admin_Schema"];

GlobalVariable.Default_Schema = AdminSchema;
// Add services to the container Postgress database
var connectionString = builder.Configuration.GetConnectionString("PostgresDbString") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<SecurityDBContext>(options =>
    options.UseNpgsql(connectionString));


// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();



builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/octet-stream" });
});

//builder.Services.AddSingleton<DialogService>();
//builder.Services.AddSyncfusionBlazor(options => { //options.IgnoreScriptIsolation = true; 
//});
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
builder.Services.AddHttpContextAccessor();
//builder.Services.AddSingleton<AuthenticationStateProvider, PersistentAuthenticationStateProvider>();

//builder.Services.AddScoped<CslaAuthenticationStateProvider>();
//builder.Services.AddScoped<IAuthenticationStateProvider>(provider=>
//provider.GetRequiredService(CslaAuthenticationStateProvider));

//builder.Services.AddScoped<AuthenticationToken>();


//builder.Services.AddAuthentication("Identity.Application").AddCookie();
//builder.Services.ConfigureApplicationCookie(options => { });

//builder.Services.ConfigureApplicationCookie(ops => { 
//    ops.ExpireTimeSpan = TimeSpan.FromMinutes(20);
//ops.SlidingExpiration = true;
//});
//builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});




builder.Services.AddAuthentication();
//builder.Services.AddScoped<AuthenticationStateProvider, BlazorServerExample.Areas.Identity.RevalidatingIdentityAuthenticationStateProvider<IdentityUser>>();
builder.Services.AddAuthorizationCore();
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
//builder.Services.AddScoped<CslaUserService>();
//builder.Services.AddCsla().WithBlazorServerSupport();

//builder.Services.AddBlazoredSessionStorage();
builder.Services.AddHttpContextAccessor();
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

//Add CSLA as an available service
builder.Services.AddCsla(cfg => cfg
  .AddAspNetCore()
  .AddServerSideBlazor()
);
builder.Services.AddHttpContextAccessor();

//
//builder.Services.AddControllersWithViews()
//    .AddNewtonsoftJson(options =>
//    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
//)
//
//builder.Services.AddDbContext<DiabetesManagementSystem.DalEfCore.DiabetesSystemDBContext>(options =>
//{
//    options.UseMySQL(builder.Configuration.GetConnectionString("DiabetesMgmtDb"));
    
//}, ServiceLifetime.Transient);

//builder.Services.AddSingleton(builder.Configuration.GetSection("EmailSettings").Get<EmailSettings>());
//builder.Services.AddScoped<IEmailService, EmailService>();
//builder.Services.AddScoped<INotificationEmailService, NotificationEmailService>();
//builder.Services.AddScoped<IUserEmailService, UserEmailService>();
//builder.Services.AddScoped<SampleService>();

var app = builder.Build();
//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo+DSMBaFt/QHJqVVhjWlpFdEBBXHxAd1p/VWJYdVt5flBPcDwsT3RfQF9jQX5bd0ZgW39bdHFRQw==;NjkzMjQyQDMyMzAyZTMyMmUzMFpSb1MzN01FL0tSTGZGTGNzMnBLanJhdHBQSjBhcjNURFpxeVhEK3VaaDA9;Mgo+DSMBMAY9C3t2VVhiQlFadVlJXGFWfVJpTGpQdk5xdV9DaVZUTWY/P1ZhSXxRdk1jUX5dc3ZVQ2RVVUE=;NjkzMjQ0QDMyMzAyZTMyMmUzMFhRNmNyNnYvSEJxZXJyQWZKM245WlhLcnl5ZXFEWHpvdUREcVhSY1lSdUk9;NjkzMjQ1QDMyMzAyZTMyMmUzMFpSb1MzN01FL0tSTGZGTGNzMnBLanJhdHBQSjBhcjNURFpxeVhEK3VaaDA9");
//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo+DSMBaFt/QHRqVVhjVFpFdEBBXHxAd1p/VWJYdVt5flBPcDwsT3RfQF9iS3xRdkZjW39ecHFTQw==;Mgo+DSMBPh8sVXJ0S0J+XE9HflRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3xSdEdhWXxecnRVRmdfVA==;ORg4AjUWIQA/Gnt2VVhkQlFadVdJXGFWfVJpTGpQdk5xdV9DaVZUTWY/P1ZhSXxRd0dhW39dcHZVRmBVUUE=;Nzk1MzMxQDMyMzAyZTM0MmUzMGJMSlc0N092czdwOWp5dXk3cVRQdDVWKzBaY1NVWUpXWFBHYXMxY3I2a2c9;Nzk1MzMyQDMyMzAyZTM0MmUzMEdTMEh2YndoZmtLZlNGYk9ZV3F2VWpxc2xVeWQ4Umc4NTFPN0VyWGhvcUU9;NRAiBiAaIQQuGjN/V0Z+WE9EaFxKVmJLYVB3WmpQdldgdVRMZVVbQX9PIiBoS35RdERhW31ec3RXRmBeU0Vz;Nzk1MzM0QDMyMzAyZTM0MmUzMGVJTU5pZDIwYkoybHk5NjVMYVBTWmszcS9vcXhhdFJ5UU5PMzBEdmhLN0k9;Nzk1MzM1QDMyMzAyZTM0MmUzMGRWU3JnWlU5YUt6dHZxMzhpVktHVnRWeEoxNmpZVGU4bkpnRkFDRVhOZDg9;Mgo+DSMBMAY9C3t2VVhkQlFadVdJXGFWfVJpTGpQdk5xdV9DaVZUTWY/P1ZhSXxRd0dhW39dcHZVRmNZVEE=;Nzk1MzM3QDMyMzAyZTM0MmUzMG80V05xMkxDaXh0aGgxVFc5amJGOWFKNFgrUmtQcDFtOWMxMjlkREpSU1U9;Nzk1MzM4QDMyMzAyZTM0MmUzMFYwZ0JyQ0YzZEQ5NlhZUFdRK0NoRGx5VTNiZjg5THY2QUsreUJKeTlFdjg9;Nzk1MzM5QDMyMzAyZTM0MmUzMGVJTU5pZDIwYkoybHk5NjVMYVBTWmszcS9vcXhhdFJ5UU5PMzBEdmhLN0k9");
//Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Mgo + DSMBaFt + QHJqVEZrXVNbdV5dVGpAd0N3RGlcdlR1fUUmHVdTRHRcQlthSn5Vck1hXHxZdnE =; Mgo + DSMBPh8sVXJ1S0R + XVFPd11dXmJWd1p / THNYflR1fV9DaUwxOX1dQl9gSXhRdUVlXXdcdXddT2U =; ORg4AjUWIQA / Gnt2VFhiQlBEfV5AQmBIYVp / TGpJfl96cVxMZVVBJAtUQF1hSn5VdEZjX3tWcnFRRmNZ; MjUwMDk0NEAzMjMxMmUzMDJlMzBBVmJQQVVrK3VnbHZrUEkwMkZSZEliNWZKdi9DTzJSVG9TWmo0SHc4TDRBPQ ==; MjUwMDk0NUAzMjMxMmUzMDJlMzBkOUd6ZGtVZ2dZaXVBUmx4dTFiY2tSOVhRdm85c29hQzRBWVpmZnBqREtrPQ ==; NRAiBiAaIQQuGjN / V0d + Xk9FdlRDX3xKf0x / TGpQb19xflBPallYVBYiSV9jS31TcEdgWXlaeHZQQmlYVA ==; MjUwMDk0N0AzMjMxMmUzMDJlMzBVYzI5ako3MjFUVDlVOU5rWDVPbE5HSWdRR0xGUzE5S3NOUUtNaTVRMXNzPQ ==; MjUwMDk0OEAzMjMxMmUzMDJlMzBITVdIYkFWdWVXZHdqaFdGdVMzUjhuNGlaM1NrZmE2ci9aeUxRZ2Fmd3dBPQ ==; Mgo + DSMBMAY9C3t2VFhiQlBEfV5AQmBIYVp / TGpJfl96cVxMZVVBJAtUQF1hSn5VdEZjX3tWcnFQTmBZ; MjUwMDk1MEAzMjMxMmUzMDJlMzBMOGpEOW9wY1lEL2dhMzJvcURxVVF2aDNQV2Nic011bU0zQ0F2STlNaFZNPQ ==; MjUwMDk1MUAzMjMxMmUzMDJlMzBDZ3lWVE1Dcy95a0ZVeU03VjNyT1diTFJ1cDZYSUtwSzJyNko5Vmg4NnBNPQ ==; MjUwMDk1MkAzMjMxMmUzMDJlMzBVYzI5ako3MjFUVDlVOU5rWDVPbE5HSWdRR0xGUzE5S3NOUUtNaTVRMXNzPQ ==");
app.UseSwagger();
app.UseSwaggerUI(c => {
if (app.Environment.IsDevelopment())
{

    c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
}
else
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
}
});

app.UseResponseCompression();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapBlazorHub();
    //app.MapHub<ChatHub>("/chathub");
    //endpoints.MapFallbackToPage("/_Host");
});
//Security.Ui.Blazor.App.IsServerSide = true;
//App.IsServerSide = true;

app.UseCsla();
app.UseCors();
//app.UseCsla(c => c
//  .DataPortal()
//    .DefaultProxy(typeof(Csla.DataPortalClient.HttpProxy), "http://localhost:8050/api/dataportal/"));
//
app.Run();









//using Csla.Configuration;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Csla.Blazor.Client.Authentication;

//namespace DiabetesManagementSystem.Ui.Blazor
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
//            //  "DiabetesManagementSystem.DalMock.DalManager,DiabetesManagementSystem.DalMock";

//            // use remote data portal server
//            app.UseCsla(c => c
//              .DataPortal()
//                .DefaultProxy(typeof(Csla.DataPortalClient.HttpProxy), "http://localhost:8050/api/dataportal/"));

//        }
//    }
//}
//// .DefaultProxy(typeof(Csla.DataPortalClient.HttpProxy), "http://DiabetesSystem.somee.com/api/dataportal/"));
