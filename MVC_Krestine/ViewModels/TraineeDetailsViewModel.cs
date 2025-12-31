using System;

namespace MVC_Krestine.ViewModels;

public class TraineeDetailsViewModel
{
    public int TraineeId { get; set; }
    public string? Name { get; set; }
    public string? ImageUrl { get; set; }
    public string? Address { get; set; }
    public int? Grade { get; set; }
    public string? DepartmentName { get; set; }

    public List<TraineeCourseResultViewModel> CourseResults { get; set; } = new();
}
