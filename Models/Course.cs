namespace CoursesCatalog.Mvc.Models;

public class Course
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
}
