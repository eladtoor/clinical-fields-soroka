using Microsoft.AspNetCore.Mvc;

namespace ClinicalFieldAssignment.Controllers
{
    public class ColorPaletteController : RootController
    {
        public IActionResult ColorPalette()
        {
            return View();
        }
    }
}
