//using AspNetCore.Unobtrusive.Ajax;
//using Login;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;
//using System.DirectoryServices.AccountManagement;
//using System.Security.Principal;
//using static Dapper.SqlMapper;

//namespace ClinicalFieldAssignment.Attributes
//{
//    [AttributeUsage(AttributeTargets.All)]
//    public class AuthenticationAttribute : Attribute, IAuthorizationFilter
//    {
//        public void OnAuthorization(AuthorizationFilterContext context)
//        {
//            var session = context.HttpContext.Session;
//            var environment = context.HttpContext.RequestServices.GetService<IWebHostEnvironment>();
//            var config = context.HttpContext.RequestServices.GetService<IConfiguration>();
//            var authorized = false;
//            var userImageUrl = string.Empty;

//            if (session.Get("PrincipalUserDetails") == null)
//            {
//                //Dev instant authentication - comment for login screen
//               // if (environment != null && environment.IsDevelopment())
//                if (false)
//                {
//                    var userName = context?.HttpContext?.User?.Identity?.Name;

//                    if (userName != null)
//                    {
//                        var identity = new GenericIdentity(userName);
//                        var userPrincipal = new ClalitUserPrincipal(identity, null);
//                        var userDetails = AD.GetUserDetails(userName);
//                        if (userDetails != null)
//                        {
//                            userPrincipal.UserDetails = userDetails;
//                            Thread.CurrentPrincipal = userPrincipal;
//                            session.SetObject("PrincipalUserDetails", userDetails);
//                            //user images url
//                            if (config != null)
//                            {
//                                userImageUrl = config.GetValue<string>("SoPic");
//                            }
//                            if (userImageUrl != null)
//                            {
//                                session.SetObject("SoPic", userImageUrl);
//                            }

//                            if (userDetails.IDCard != null)
//                            {
//                                session.SetString("IDCard", userDetails.IDCard);
//                            }
//                            if (userDetails.FirstName != null)
//                            {
//                                session.SetString("FirstName", userDetails.FirstName);
//                            }
//                            if (userDetails.LastName != null)
//                            {
//                                session.SetString("LastName", userDetails.LastName);
//                            }

//                            authorized = true;
//                        }
//                    }
//                }

//                if (context != null && !authorized)
//                {
//                    if (context.HttpContext.Request.IsAjaxRequest())
//                    {
//                        context.Result = new UnauthorizedResult();
//                    }
//                    else
//                    {
//                        context.Result = new RedirectToActionResult("Login", "Login", new { path = context.HttpContext.Request.Path });
//                    }
//                }
//            }
//        }
//    }
//}
