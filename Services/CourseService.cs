using CoursesCatalog.Mvc.Models;
using CoursesCatalog.Mvc.ViewModels;

namespace CoursesCatalog.Mvc.Services;

public class CourseService
{
    private readonly List<Course> _courses = new()
    {
        new Course { Id=1, CourseCode="CS101", Name="Cơ Sở Lập Trình", Department="Toán Tin", Instructor="ThS. Nguyễn Hiền Lương", Credits=3, Capacity=60, Enrolled=58, TuitionFee=2_500_000, Schedule="Thứ 2 & 4 — 07:30–09:00", IsActive=true },
        new Course { Id=2, CourseCode="CS201", Name="Cấu trúc Dữ liệu & Giải thuật", Department="Toán Tin", Instructor="ThS. Hà Văn Thảo", Credits=4, Capacity=50, Enrolled=45, TuitionFee=3_200_000, Schedule="Thứ 3 & 5 — 09:15–11:00", IsActive=true },
        new Course { Id=3, CourseCode="MATH101", Name="Giải tích 1", Department="Toán - Tin", Instructor="PGS. Lý Kim Hà", Credits=4, Capacity=80, Enrolled=76, TuitionFee=2_800_000, Schedule="Thứ 2 & 4 — 13:00–15:00", IsActive=true },
        new Course { Id=4, CourseCode="ENG201", Name="Tiếng Anh", Department="Ngoại ngữ", Instructor="ThS. Phạm Quỳnh Anh", Credits=3, Capacity=40, Enrolled=40, TuitionFee=2_000_000, Schedule="Thứ 6 — 07:30–10:30", IsActive=true },
        new Course { Id=5, CourseCode="CS301", Name="Lý Thuyết Thống Kê", Department="Toán Tin", Instructor="TS. Tô Đức Khánh", Credits=3, Capacity=45, Enrolled=30, TuitionFee=3_500_000, Schedule="Thứ 7 — 08:00–11:00", IsActive=true },
        new Course { Id=6, CourseCode="CS401", Name="Nhập Môn Trí tuệ Nhân tạo", Department="Toán Tin", Instructor="PGS. Nguyễn Thanh Bình", Credits=4, Capacity=35, Enrolled=35, TuitionFee=4_000_000, Schedule="Thứ 3 & 5 — 13:00–15:00", IsActive=true },
        new Course { Id=7, CourseCode="PHYS101", Name="Vật lý Đại cương", Department="Vật Lý", Instructor="TS. Hoàng Đức Việt", Credits=3, Capacity=100, Enrolled=88, TuitionFee=2_200_000, Schedule="Thứ 2 — 07:30–10:30", IsActive=true },
        new Course { Id=8, CourseCode="SE301", Name="Lịch Sử Đảng", Department="Chính Trị", Instructor="TS. Nguyễn Thị Thu", Credits=3, Capacity=50, Enrolled=22, TuitionFee=3_000_000, Schedule="Thứ 4 & 6 — 09:15–11:00", IsActive=false },
    };

    // ── Queries ──────────────────────────────────────────────────────────
    public List<Course> GetAll() => _courses;

    public Course? GetById(int id) => _courses.FirstOrDefault(c => c.Id == id);

    /// <summary>
    /// Bài tập 1: tìm kiếm thêm theo Department
    /// </summary>
    public List<Course> Search(string? keyword, string? department, decimal? minFee)
    {
        var query = _courses.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(c =>
                c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                c.CourseCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                c.Instructor.Contains(keyword, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(department))
            query = query.Where(c =>
                c.Department.Contains(department, StringComparison.OrdinalIgnoreCase));

        if (minFee.HasValue)
            query = query.Where(c => c.TuitionFee >= minFee.Value);

        return query.ToList();
    }

    public CourseStatsViewModel GetStats()
    {
        var byDept = _courses
            .GroupBy(c => c.Department)
            .Select(g => new DepartmentStat
            {
                Department = g.Key,
                CourseCount = g.Count(),
                TotalEnrolled = g.Sum(c => c.Enrolled)
            })
            .OrderByDescending(d => d.CourseCount)
            .ToList();

        return new CourseStatsViewModel
        {
            TotalCourses = _courses.Count,
            ActiveCourses = _courses.Count(c => c.IsActive),
            TotalEnrolled = _courses.Sum(c => c.Enrolled),
            TotalCapacity = _courses.Sum(c => c.Capacity),
            AverageTuition = _courses.Average(c => c.TuitionFee),
            ByDepartment = byDept
        };
    }

    /// <summary>
    /// Bài tập 2: dùng CourseCode do user nhập
    /// </summary>
    public void Create(CourseCreateViewModel vm)
    {
        var newId = _courses.Max(c => c.Id) + 1;
        _courses.Add(new Course
        {
            Id = newId,
            CourseCode = vm.CourseCode,
            Name = vm.Name,
            Department = vm.Department,
            Instructor = vm.Instructor,
            Credits = vm.Credits,
            Capacity = vm.Capacity,
            Enrolled = 0,
            TuitionFee = vm.TuitionFee,
            Schedule = vm.Schedule,
            IsActive = true
        });
    }

    // ── Mapping helpers ──────────────────────────────────────────────────
    public static CourseListItemViewModel ToListItem(Course c) => new()
    {
        Id = c.Id, CourseCode = c.CourseCode, Name = c.Name,
        Department = c.Department, Instructor = c.Instructor,
        Credits = c.Credits, Capacity = c.Capacity, Enrolled = c.Enrolled,
        TuitionFee = c.TuitionFee, Schedule = c.Schedule, IsActive = c.IsActive
    };
}
