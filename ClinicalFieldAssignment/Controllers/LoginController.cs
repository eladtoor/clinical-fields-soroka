//using Login;
//using Microsoft.AspNetCore.Mvc;
//using System.Runtime.Versioning;
//using System.Security.Cryptography.X509Certificates;

//namespace ClinicalFieldAssignment.Controllers
//{
//    public class LoginController : Controller
//    {
//        public IActionResult Login()
//        {
//            //reset
//            HttpContext.Session.Clear();


//            var loginModel = new LoginInfo(AD.GetDomainList());


//            if (User.Identity?.Name != null)
//            {
//                loginModel.User = User.Identity.Name[(User.Identity.Name.IndexOf('\\') + 1)..];
//            }


//            return View(loginModel);
//        }

//        public IActionResult LoginAjax()
//        {
//            var loginModel = new LoginInfo(AD.GetDomainList());


//            if (User.Identity?.Name != null)
//            {
//                loginModel.User = User.Identity.Name[(User.Identity.Name.IndexOf('\\') + 1)..];
//            }


//            return PartialView(loginModel);
//        }

//        [HttpPost]
//        public IActionResult LoginAttempt(LoginInfo loginInfo)
//        {
//            var res = false;
//            var path = loginInfo.Path;
//            var config = HttpContext.RequestServices.GetService<IConfiguration>();
//            var userImageUrl = string.Empty;


//            if (loginInfo.User != null && loginInfo.Pass != null && loginInfo.SelectedDomain != null)
//            {
//                res = AD.ValidatePassAndLogin(loginInfo.User, loginInfo.Pass, loginInfo.SelectedDomain);
//            }

//            if (res)
//            {
//                var currentUser = (ClalitUserPrincipal?)Thread.CurrentPrincipal;

//                if (currentUser != null)
//                {
//                    HttpContext.User = currentUser;
//                    if (currentUser.UserDetails != null)
//                    {
//                        var userDetails = currentUser.UserDetails;
//                        var session = HttpContext.Session;

//                        HttpContext.Session.SetObject("PrincipalUserDetails", currentUser.UserDetails);
//                        var IDCard = currentUser?.UserDetails.IDCard;
//                        var UserName = currentUser?.UserDetails.UserName;

//                        if (IDCard != null)
//                        {
//                            session.SetString("IDCard", IDCard);
//                        }
//                        if (UserName != null)
//                        {
//                            session.SetString("UserName", UserName);
//                        }
//                        if (userDetails.FirstName != null)
//                        {
//                            session.SetString("FirstName", userDetails.FirstName);
//                        }
//                        if (userDetails.LastName != null)
//                        {
//                            session.SetString("LastName", userDetails.LastName);
//                        }
//                        if (config != null)
//                        {
//                            userImageUrl = config.GetValue<string>("SoPic");
//                        }
//                        if (userImageUrl != null)
//                        {
//                            session.SetObject("SoPic", userImageUrl);
//                        }
//                    }
//                }
//            }

            


//            return Json(new { res, path });
//        }
//    }
//}
