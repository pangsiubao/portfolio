using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Auth;
using PortfolioApi.Data;
using PortfolioApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PortfolioDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");      // 5. vóór authenticatie
app.UseAuthentication();      // 6. wie ben je? (leest de cookie)
app.UseAuthorization();       //    wat mag je?
app.MapControllers();

app.Run();