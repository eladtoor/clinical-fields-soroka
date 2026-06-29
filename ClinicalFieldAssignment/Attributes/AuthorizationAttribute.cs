//using Login;
//using MedicalFieldsAssignment.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;

//namespace ClinicalFieldAssignment.Attributes
//{
//    [AttributeUsage(AttributeTargets.All)]
//    public class AuthorizationAttribute : Attribute, IAuthorizationFilter
//    {
//        public void OnAuthorization(AuthorizationFilterContext context)
//        {
//            var session = context.HttpContext.Session;
//            var authorized = session.GetObject<bool>("IsAuthorized");

//            //AuthorizeFromDB

//            var config = context.HttpContext.RequestServices.GetService<IConfiguration>();
//            var conn = config.GetConnectionString("DB");
//            var userName = session.GetString("UserName");
//            var sectorCode = string.Empty;
//            var permissionGroups = config.GetSection("PermissionGroups").Get<List<PermissionGroup>>();

//            //Admin
//            if (permissionGroups != null)
//            {
//                using (var DA = new DataAccess())
//                {
//                    sectorCode = DA.Admin(userName);
//                }
//                if (!string.IsNullOrEmpty(sectorCode))
//                {
//                    session.SetString("SectorCode", sectorCode);
//                    session.SetString("SectorDesc", permissionGroups.Where(x => x.Sector == sectorCode).Single().Desc);
//                    authorized = true;
//                }
//                else //normal Login
//                {
//                    for (int i = 0; i < permissionGroups.Count() && !authorized; i++)
//                    {
//                        authorized = AD.ValidateGroup(userName, permissionGroups[i].Group);
//                        if (authorized)
//                        {
//                            var sector = permissionGroups[i].Sector;
//                            var desc = permissionGroups[i].Desc;
//                            session.SetString("SectorCode", sector);
//                            session.SetString("SectorDesc", desc);
//                        }
//                    }
//                }
//            }

//            //Normal



//            if (!authorized)
//            {
//                //add condition instead of true אם שייך לקבוצה
//                authorized = true;

//                if (authorized)
//                {
//                    session.SetObject("IsAuthorized", authorized);
//                    var logger = NLog.LogManager.GetLogger("AuthorizationAttribute");
//                    logger.Info("User Logged");
//                }
//            }


//            if (!authorized)
//            {
//                context.Result = new ViewResult { ViewName = "UnAuthorized" };
//            }
//        }
//    }
//}
