using System.Web.Mvc;

namespace RMS_Service.Areas.FNGL
{
    public class FNGLAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "FNGL";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "FNGL_default",
                "FNGL/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}