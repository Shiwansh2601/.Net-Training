using System;
using System.Diagnostics;
using EmployeeManagementApp.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EmployeeManagementApp.Controllers
{
    /// <summary>
    /// Home Controller managing the landing page and Global Exception Handling display.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // GET: /
        public IActionResult Index()
        {
            // If user is already logged in, redirect them directly to the Employee dashboard
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Employee");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Global Exception Handling Endpoint.
        /// Configured in Program.cs with: app.UseExceptionHandler("/Home/Error")
        /// Whenever an unhandled exception occurs in any controller or action,
        /// ASP.NET Core redirects here, preserving the original exception information.
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            // Retrieve exception details from the HttpContext diagnostic feature
            var exceptionHandlerFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

            var model = new ErrorViewModel
            {
                RequestId = requestId,
                StatusCode = statusCode ?? 500,
                ErrorMessage = exceptionHandlerFeature?.Error.Message ?? "An unexpected server error occurred.",
                Path = exceptionHandlerFeature?.Path,
                ExceptionType = exceptionHandlerFeature?.Error.GetType().Name
            };

            if (exceptionHandlerFeature?.Error != null)
            {
                _logger.LogError(exceptionHandlerFeature.Error,
                    "Unhandled exception occurred at path {Path} with RequestId {RequestId}",
                    model.Path, model.RequestId);
            }

            return View(model);
        }

        /// <summary>
        /// Educational helper action: triggers an intentional exception so you can
        /// verify how the Global Exception Handler and custom Error View work!
        /// Test URL: /Home/SimulateError
        /// </summary>
        public IActionResult SimulateError()
        {
            throw new InvalidOperationException("This is a simulated exception to demonstrate ASP.NET Core Exception Handling!");
        }
    }
}
