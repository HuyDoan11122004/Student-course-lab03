using System.ComponentModel.DataAnnotations;

namespace CoursesCatalog.Mvc.ViewModels;

// ── List item ──────────────────────────────────────────────────────────────
public class CourseListItemViewModel
{
    public int Id { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public int Credits { get; set; }
    public int Capacity { get; set; }
    public int Enrolled { get; set; }
    public decimal TuitionFee { get; set; }
    public string Schedule { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public string EnrollmentStatus =>
        Enrolled >= Capacity ? "Đầy" :
        Enrolled >= Capacity * 0.8 ? "Gần đầy" : "Còn chỗ";

    public string EnrollmentBadgeClass =>
        Enrolled >= Capacity ? "badge-danger" :
        Enrolled >= Capacity * 0.8 ? "badge-warning" : "badge-success";
}

// ── Detail ─────────────────────────────────────────────────────────────────
public class CourseDetailViewModel : CourseListItemViewModel { }

// ── Stats ──────────────────────────────────────────────────────────────────
public class CourseStatsViewModel
{
    public int TotalCourses { get; set; }
    public int ActiveCourses { get; set; }
    public int TotalEnrolled { get; set; }
    public int TotalCapacity { get; set; }
    public decimal AverageTuition { get; set; }
    public List<DepartmentStat> ByDepartment { get; set; } = new();
}

public class DepartmentStat
{
    public string Department { get; set; } = string.Empty;
    public int CourseCount { get; set; }
    public int TotalEnrolled { get; set; }
}

// ── Search ─────────────────────────────────────────────────────────────────
public class CourseSearchViewModel
{
    public string? Keyword { get; set; }
    public string? Department { get; set; }   // mở rộng bài tập 1
    public decimal? MinFee { get; set; }
    public List<CourseListItemViewModel> Results { get; set; } = new();
    public bool HasSearched { get; set; }
}

// ── Create ─────────────────────────────────────────────────────────────────
public class CourseCreateViewModel
{
    [Required(ErrorMessage = "Mã khóa học không được để trống")]
    [StringLength(20, ErrorMessage = "Mã khóa học tối đa 20 ký tự")]
    public string CourseCode { get; set; } = string.Empty;   // bài tập 2: user tự nhập

    [Required(ErrorMessage = "Tên khóa học không được để trống")]
    [StringLength(200, ErrorMessage = "Tên khóa học tối đa 200 ký tự")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Khoa/Bộ môn không được để trống")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "Giảng viên không được để trống")]
    public string Instructor { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "Số tín chỉ phải từ 1 đến 10")]
    public int Credits { get; set; }

    [Range(1, 500, ErrorMessage = "Sĩ số tối đa phải lớn hơn 0")]
    public int Capacity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Học phí không được âm")]
    public decimal TuitionFee { get; set; }

    [Required(ErrorMessage = "Lịch học không được để trống")]
    public string Schedule { get; set; } = string.Empty;
}
