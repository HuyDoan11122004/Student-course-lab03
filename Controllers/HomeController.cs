using Microsoft.AspNetCore.Mvc;

namespace CoursesCatalog.Mvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Trang chủ";
        return View();
    }
}
