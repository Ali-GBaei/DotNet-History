using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DotNetHistory.Models;
using DotNetHistory.Services;

namespace DotNetHistory.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly DotNetVersionService _versionService;
    private readonly LocalizationService _localizationService;

    public HomeController(ILogger<HomeController> logger, DotNetVersionService versionService, LocalizationService localizationService)
    {
        _logger = logger;
        _versionService = versionService;
        _localizationService = localizationService;
    }

    public IActionResult Index()
    {
        var culture = HttpContext.Request.Cookies["culture"] ?? "en";
        ViewBag.Culture = culture;
        ViewBag.Localization = _localizationService;
        
        var versions = _versionService.GetAllVersions();
        return View(versions);
    }

    public IActionResult Version(string id)
    {
        var culture = HttpContext.Request.Cookies["culture"] ?? "en";
        ViewBag.Culture = culture;
        ViewBag.Localization = _localizationService;
        
        var versions = _versionService.GetAllVersions();
        var version = versions.FirstOrDefault(v => v.VersionNumber == id);
        
        if (version == null)
        {
            return NotFound();
        }
        
        return View(version);
    }

    [HttpPost]
    public IActionResult SetLanguage(string culture, string returnUrl)
    {
        Response.Cookies.Append("culture", culture, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddYears(1),
            HttpOnly = false,
            Secure = false,
            SameSite = SameSiteMode.Lax
        });
        
        return LocalRedirect(returnUrl ?? "/");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
