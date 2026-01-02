using System;

namespace MVC_Krestine.ViewModels;

public class TraineeCourseResultViewModel
{
    public int CourseResultsId { get; set; } // From CrsResults
    public string? CourseTitle { get; set; }
    public int TraineeDegree { get; set; } // From CrsResults
    public int MinDegree { get; set; }     // From Courses
    public int TotalDegree { get; set; }   // From Courses (Degree)
}