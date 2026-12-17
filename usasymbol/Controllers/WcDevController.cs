using Microsoft.AspNetCore.Mvc;

namespace USASymbol.Controllers;

/// <summary>White Cube component gallery. Development environment only (404 elsewhere), noindex.</summary>
public sealed class WcDevController : Controller
{
    private readonly IWebHostEnvironment _env;

    public WcDevController(IWebHostEnvironment env) => _env = env;

    [HttpGet("/dev/wc")]
    public IActionResult Index()
    {
        if (!_env.IsDevelopment()) return NotFound();
        return View("~/Views/WcDev/Index.cshtml");
    }
}
