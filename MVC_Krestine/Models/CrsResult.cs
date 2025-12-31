using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Krestine.Models;

public class CrsResult
{
    public int Id { get; set; }

    [Required]
    [LessThanCourseDegree]
    public int Degree { get; set; }

    // --------------------------- Key Relations --------------------------
    //[ForeignKey("Course")]
    public int? CourseId { get; set; }
    public Course? Course { get; set; }

    //[ForeignKey("Trainee")]
    public int? TraineeId { get; set; }
    public Trainee? Trainee { get; set; }
}
