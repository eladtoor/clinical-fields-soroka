using ClinicalFieldAssignment.Models;
using ClinicalFieldAssignment.Models.Home;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;


namespace ClinicalFieldAssignment.Controllers
{
    public class HomeController : RootController
    {
        public IActionResult Home()
        {
            var model = new HomeVM();

            //using (var DA = new DataAccess())
            //{

            //}

            return View(model);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
