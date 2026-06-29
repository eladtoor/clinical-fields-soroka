using Microsoft.AspNetCore.Mvc;

namespace ClinicalFieldAssignment.Controllers
{
    public class ComponentsController : RootController
    {
        public IActionResult Components()
        {
            return View();
        }
    }
}
