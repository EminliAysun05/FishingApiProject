using Microsoft.AspNetCore.Mvc;

namespace FishingApiUniProject.Controllers;

public class AccountController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
