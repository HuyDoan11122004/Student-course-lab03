using CoursesCatalog.Mvc.Services;
using CoursesCatalog.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CoursesCatalog.Mvc.Controllers;

public class CoursesController : Controller
{
    private readonly CourseService _courseService;

    public CoursesController(CourseService courseService)
    {
        _courseService = courseService;
    }

    // GET /Courses
    public IActionResult Index()
    {
        ViewData["Title"] = "Danh sách Khóa học";
        var courses = _courseService.GetAll()
            .Select(CourseService.ToListItem)
            .ToList();
        return View(courses);
    }

    // GET /Courses/Detail/1
    public IActionResult Detail(int id)
    {
        var course = _courseService.GetById(id);
        if (course is null) return NotFound();

        ViewData["Title"] = course.Name;
        var vm = CourseService.ToListItem(course);
        return View(vm);
    }

    // GET /Courses/Stats
    public IActionResult Stats()
    {
        ViewData["Title"] = "Thống kê Khóa học";
        return View(_courseService.GetStats());
    }

    // GET /Courses/Search
    // GET /Courses/Search?keyword=...&department=...&minFee=...
    public IActionResult Search(string? keyword, string? department, decimal? minFee)
    {
        ViewData["Title"] = "Tìm kiếm Khóa học";
        var vm = new CourseSearchViewModel
        {
            Keyword = keyword,
            Department = department,
            MinFee = minFee,
            HasSearched = Request.Query.Count > 0
        };

        if (vm.HasSearched)
        {
            vm.Results = _courseService
                .Search(keyword, department, minFee)
                .Select(CourseService.ToListItem)
                .ToList();
        }

        return View(vm);
    }

    // GET /Courses/Create
    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Thêm Khóa học mới";
        return View(new CourseCreateViewModel());
    }

    // POST /Courses/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CourseCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Thêm Khóa học mới";
            return View(vm);
        }

        _courseService.Create(vm);
        TempData["SuccessMessage"] = $"Đã thêm khóa học \"{vm.Name}\" thành công!";
        return RedirectToAction(nameof(Index));
    }
}
