using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Bookstore.Web.Areas
{
    /// <summary>
    /// Replaces the legacy MVC5 AreaRegistration for the Admin area.
    /// Call <see cref="MapAdminAreaRoute"/> from Program.cs endpoint routing.
    /// </summary>
    public static class AdminAreaRegistration
    {
        public static string AreaName => "Admin";

        // [PORT-TODO: Call AdminAreaRegistration.MapAdminAreaRoute(app) from Program.cs endpoint routing configuration]
        public static void MapAdminAreaRoute(IEndpointRouteBuilder endpoints)
        {
            endpoints.MapAreaControllerRoute(
                name: "Admin_default",
                areaName: AreaName,
                pattern: "Admin/{controller}/{action=Index}/{id?}");
        }
    }
}
