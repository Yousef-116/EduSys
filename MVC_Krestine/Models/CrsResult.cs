using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Krestine.Models;

public class CrsResult
{
    public int Id { get; set; }

    // [Range(1, 100, ErrorMessage = "Degree must be between 1 and 100")]
    [Required(ErrorMessage = "Degree is required")]
    [LessThanCourseDegree]
    public int Degree { get; set; }

    [Required(ErrorMessage = "Course selection is required")]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Required(ErrorMessage = "Trainee is required")]
    public int TraineeId { get; set; }
    public Trainee? Trainee { get; set; }
}