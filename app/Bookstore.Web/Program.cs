// This file replaces Global.asax + Global.asax.cs + Startup.cs.
// Global.asax handlers (Application_Start, Application_Error) have been
// migrated to ASP.NET Core middleware and service registration below.

using NLog;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

// NLog: Setup NLog for Dependency injection
builder.Logging.ClearProviders();
builder.Host.UseNLog();

// Register MVC services (replaces FilterConfig.RegisterGlobalFilters)
builder.Services.AddControllersWithViews();

// Autofac DI container
builder.Host.UseServiceProviderFactory(new Autofac.Extensions.DependencyInjection.AutofacServiceProviderFactory());

// Make IConfiguration accessible where needed
// (replaces the legacy static ConfigurationManager pattern)
builder.Services.AddHttpContextAccessor();

// [PORT-TODO: Register application-specific services from Autofac modules here]

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    // Application_Error → centralised exception handler
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Area route (replaces AreaRegistration.RegisterAllAreas())
app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Default route (replaces RouteConfig.RegisterRoutes)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
