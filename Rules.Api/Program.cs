using Csla.Configuration;
using Rule.Library.Configuration;
using Rule.DalEfCore.Configuration;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// Register SecurityDBContext with DI container
builder.Services.AddDbContext<Rule.DalEfCore.Configuration.SecurityDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PostgresDbString")));
// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSecurityDalEfCore();
builder.Services.AddSecurityObjectFactories();

// Register CSLA services
builder.Services.AddCsla();

// Register the IDataPortal service for Rule_AlertList

// Register Swagger generator
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

app.UseCors("AllowAllOrigins");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Enable middleware to serve generated Swagger as a JSON endpoint
app.UseSwagger();

// Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.)
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    c.RoutePrefix = string.Empty; // Serve Swagger UI at the app's root
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();