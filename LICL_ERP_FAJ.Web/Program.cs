using LICL_ERP_FAJ.Data.Context;
using LICL_ERP_FAJ.Data.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<LoginRepository>();
builder.Services.AddScoped<ContratoSeguridadRepository>();
builder.Services.AddScoped<LocalSeguridadRepository>();

// Logistica Repositories
builder.Services.AddScoped<UnidadMedidaRepository>();
builder.Services.AddScoped<MarcaRepository>();
builder.Services.AddScoped<FamiliaRepository>();
builder.Services.AddScoped<LogisticaSharedRepository>();

// Caja Chica Repositories
builder.Services.AddScoped<MaestrosRepository>();
builder.Services.AddScoped<CajaChicaRepository>();
builder.Services.AddScoped<IContabilidadRepository, ContabilidadRepository>();
builder.Services.AddScoped<ILogisticaRepository, LogisticaRepository>();
builder.Services.AddScoped<IMaestrosGeneralRepository, MaestrosGeneralRepository>();
builder.Services.AddScoped<IRRHHRepository, RRHHRepository>();

builder.Services.AddHttpContextAccessor(); 

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; 
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); 
app.UseRouting();

app.UseAuthentication(); 
app.UseAuthorization();
app.UseSession(); 

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}"); // Default to Login

app.Run();
