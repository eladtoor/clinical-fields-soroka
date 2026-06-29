using Microsoft.AspNetCore.Mvc.Routing;
using System.Reflection;
using AspNetCore.Unobtrusive.Ajax;
using Microsoft.AspNetCore.Authentication.Negotiate;
using NLog;
using NLog.Web;
using ClinicalFieldAssignment;
using System.Configuration;
using OfficeOpenXml;



ExcelPackage.License.SetNonCommercialOrganization("Soroka");

//NLog Logger
var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Register Route Transformer Service
builder.Services.AddTransient<RouteTransformer>();

//NLog
builder.Logging.ClearProviders();
builder.Host.UseNLog();

//Session
var projectName = Assembly.GetCallingAssembly().GetName().Name;
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.Name = projectName;
    options.Cookie.IsEssential = true;
});


//Unobtrusive Ajax
builder.Services.AddUnobtrusiveAjax();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
    builder.Services.AddWebOptimizer(pipeline =>
    {
        pipeline.AddCssBundle("/css/bundle.css"
            , "css/**/*.css"
            );
        pipeline.AddJavaScriptBundle("/js/bundle.js"
           , "js/**/*.js"
           );
    });
}
else
{
    builder.Services.AddWebOptimizer(pipeline =>
    {
        pipeline.AddCssBundle("css/bundle.css"
            , "lib/font-awesome/css/all.css"
            , "lib/bootstrap/dist/css/bootstrap.css"
            , "lib/eonasdan/tempus-dominus/dist/css/tempus-dominus.css"
            , "lib/datatables.net-bs5/datatables.bootstrap5.css"
            , "lib/sweetalert2/sweetalert2.css"
            , "lib/choices.js/choices.css"
            , "css/**/*.css"
            );
        pipeline.AddJavaScriptBundle("js/bundle.js"
           , "lib/jquery/jquery.js"
           , "lib/jquery-ajax-unobtrusive/jquery.unobtrusive-ajax.js"
           , "lib/popperjs/core/dist/umd/popper.js"
           , "lib/bootstrap/dist/js/bootstrap.js"
           , "lib/eonasdan/tempus-dominus/dist/js/tempus-dominus.js"
           , "lib/eonasdan/tempus-dominus/dist/js/jquery-provider.js"
           , "lib/sweetalert2/sweetalert2.js"
           , "lib/datatables.net/datatables.js"
           , "lib/datatables.net-bs5/datatables.bootstrap5.js"
           , "lib/choices.js/choices.js"
           , "js/**/*.js"
           );
    });
}

builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
   .AddNegotiate();

builder.Services.AddAuthorization(options =>
{
    // By default, all incoming requests will be authorized according to the default policy.
    options.FallbackPolicy = options.DefaultPolicy;
});

//-------------------------------------------------------------------------------------------------
if (ConfigReader.Configuration == null)
{
    ConfigReader.Configuration = builder.Configuration;
}

try
{
    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }
    app.UseWebOptimizer();
    app.UseSession();
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseUnobtrusiveAjax();
    app.UseRouting();

    app.UseMiddleware<NLogRequestPostedBodyMiddleware>(new NLogRequestPostedBodyMiddlewareOptions());

    //Authentication
    app.UseAuthentication();

    //Authorization
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=StudentAssignment}/{action=StudentAssignment}/{id?}");

    app.MapDynamicControllerRoute<RouteTransformer>(pattern: "{controller}/{action?}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex);
    throw;
}
finally
{
    LogManager.Shutdown();
}


public class RouteTransformer : DynamicRouteValueTransformer
{
    public override async ValueTask<RouteValueDictionary> TransformAsync(HttpContext httpContext, RouteValueDictionary values)
    {
        await Task.Run(() =>
        {
            values["action"] = values["action"] ?? values["controller"];
        });


        return values;
    }
}

public static class ConfigReader
{
    public static IConfiguration? Configuration;
}