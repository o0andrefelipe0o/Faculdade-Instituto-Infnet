using AgenciaTurismo.Data;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// As mensagens padrão do model binding traduzidas para português.
builder.Services.AddRazorPages()
    .AddMvcOptions(options =>
    {
        var mensagens = options.ModelBindingMessageProvider;
        mensagens.SetValueMustNotBeNullAccessor(_ => "Este campo é obrigatório.");
        mensagens.SetMissingBindRequiredValueAccessor(campo => $"O campo {campo} é obrigatório.");
        mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
        mensagens.SetUnknownValueIsInvalidAccessor(campo => $"O valor informado não é válido para {campo}.");
        mensagens.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' é inválido.");
        mensagens.SetValueMustBeANumberAccessor(campo => $"O campo {campo} deve ser um número.");
        mensagens.SetNonPropertyValueMustBeANumberAccessor(() => "O valor deve ser um número.");
    });

builder.Services.AddDbContext<AgenciaTurismoContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("AgenciaTurismoConnection"),
        sqlite => sqlite.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
    )
);

builder.Services.AddSingleton<LogService>();

builder.Services.AddScoped<IPacoteService, PacoteService>();
builder.Services.AddScoped<IReservaService, ReservaService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.Cookie.Name = "AgenciaTurismo.Auth";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// pt-BR para formatar moeda/data e interpretar valores digitados com vírgula.
var culturaBrasil = new CultureInfo("pt-BR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culturaBrasil),
    SupportedCultures = new List<CultureInfo> { culturaBrasil },
    SupportedUICultures = new List<CultureInfo> { culturaBrasil }
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();

// Exercício 12 - A autenticação precisa vir antes da autorização no pipeline.
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
