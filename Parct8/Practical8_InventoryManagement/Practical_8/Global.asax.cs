using System.Web.Mvc;
using System.Web.Routing;
using Practical_8.Data;

namespace Practical_8
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            DbInitializer.EnsureCreated();
        }
    }
}
