using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Configuration;
//using ClinicalFieldAssignment.Attributes;


namespace ClinicalFieldAssignment.Controllers
{
    //[Authentication]
    //[Authorization]
    public class RootController : Controller
    {
        public ISession? Session { get; set; }
        public IConfiguration? Configuration { get; set; }
        public ILogger? Logger { get; set; }
        public IActionResult Index()
        {
            return View();
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            Session = HttpContext.Session;
            Configuration = HttpContext.RequestServices.GetService<IConfiguration>();
            Logger = HttpContext.RequestServices.GetService<ILogger>();
            Session.SetInt32("HeartBeat", DateTime.Now.Millisecond);

            if (string.IsNullOrEmpty(Session.GetString("SectorCode")))
            {
                Session.SetString("SectorCode", "0001");
            }
        }
    }
}
