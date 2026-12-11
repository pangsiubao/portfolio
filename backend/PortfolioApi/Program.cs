using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Auth;
using PortfolioApi.Data;
using PortfolioApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PortfolioDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection"),
    // Azure SQL (serverless) pauzeert na 15 minuten: de eerste verbinding daarna mag even mislukken.
    sql => sql.EnableRetryOnFailure()));

// 1. Identity: gebruikers en rollen, opgeslagen via EF Core in dezelfde database.
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
    })
    .AddEntityFrameworkStores<PortfolioDbContext>();

// 2. De authenticatiecookie: geen redirect naar een loginpagina, maar 401 en 403.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "PortfolioAuth";
    options.Cookie.HttpOnly = true;               // JavaScript kan de cookie niet lezen
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // cookie alleen via HTTPS
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

// 2b. CSRF-bescherming: de API verwacht het token in de header X-CSRF-TOKEN.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "PortfolioCsrf";
    options.Cookie.HttpOnly = true;
    // Secure zodra het verzoek via HTTPS binnenkomt (in Azure altijd, dankzij UseForwardedHeaders).
    // 'Always' kan hier niet: lokaal (http://localhost) weigert antiforgery dan elk verzoek.
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// 2c. Achter een proxy (Azure Container Apps, nginx) komt het verzoek via HTTP binnen.
//     De proxy zet in X-Forwarded-Proto dat de browser HTTPS gebruikte; dit laat ASP.NET die header geloven.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear(); // het IP-adres van de Azure-proxy ligt niet vast
    options.KnownProxies.Clear();
});

// 3. Autorisatie: alleen Editor en Admin mogen schrijven. Admin staat er expliciet bij.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Policies.KanSchrijven, policy => policy.RequireRole(Rollen.Editor, Rollen.Admin));

// 4. CORS voor de latere React-SPA: die moet de cookie mee kunnen sturen.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

builder.Services.AddScoped<PortfolioApi.Services.ProjectService>();
builder.Services.AddScoped<PortfolioApi.Services.BlogpostService>();

var app = builder.Build();

app.UseForwardedHeaders();    // als eerste: daarna weet de app dat het verzoek eigenlijk HTTPS was

// Alleen in Docker Compose (Database__MigrateOnStartup=true): migraties uitvoeren bij het starten.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<PortfolioDbContext>().Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");      // 5. vóór authenticatie
app.UseAuthentication();      // 6. wie ben je? (leest de cookie)
app.UseAuthorization();       //    wat mag je?

// 7. CSRF-controle: elk schrijfverzoek moet een geldig token in de header X-CSRF-TOKEN hebben.
//    Staat ná UseAuthorization: zonder login krijg je dus nog steeds eerst 401, als Gast 403.
app.Use(async (context, next) =>
{
    var methode = context.Request.Method;
    if (HttpMethods.IsPost(methode) || HttpMethods.IsPut(methode) || HttpMethods.IsDelete(methode))
    {
        var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
        if (!await antiforgery.IsRequestValidAsync(context))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { fout = "Ongeldig of ontbrekend CSRF-token. Vraag een nieuw token op via GET /api/auth/csrf." });
            return;
        }
    }
    await next();
});

app.MapControllers();

app.Run();