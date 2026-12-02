using Demo.PL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Demo.PL.Controllers
{
    public class HomeController : Controller
    {
        #region Public Pages
        [AllowAnonymous]
        public IActionResult Index() => View();

        [AllowAnonymous]
        public IActionResult Privacy() => View();

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
            => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        #endregion

        #region Application Error Pages
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult ServerError()
        {
            Response.StatusCode = StatusCodes.Status500InternalServerError;
            return View("InternalServerError");
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult StatusCodePage(int code)
        {
            Response.StatusCode = code;
            return View(code == StatusCodes.Status404NotFound ? "NotFound" : "InternalServerError");
        }
        #endregion
    }
}

