using CityBreaks.Web.Data;
using Microsoft.EntityFrameworkCore;
using CityBreaks.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Registro do contexto do Entity Framework Core com SQLite.
builder.Services.AddDbContext<CityBreaksContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("CityBreaksConnection")
    )
);

// Registro do serviço de consulta de cidades.
builder.Services.AddScoped<ICityService, CityService>();

// Registro do serviço de propriedades.
builder.Services.AddScoped<IPropertyService, PropertyService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
