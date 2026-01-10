using System;
using System.ComponentModel.DataAnnotations;

namespace MVC_Krestine.Models;

public class LessThanCourseDegreeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var crsResult = (CrsResult)validationContext.ObjectInstance;

        // First check if CourseId is set
        if (crsResult.CourseId == null || crsResult.CourseId == 0)
        {
            // Don't validate if CourseId isn't set - this will be caught by CourseId's [Required]
            return ValidationResult.Success;
        }

        var degree = (int?)value;
        if (degree == null)
        {
            return ValidationResult.Success; // [Required] will handle null
        }

        var dbContext = validationContext.GetService(typeof(ItiContext)) as ItiContext;

        if (dbContext == null)
        {
            // If we can't get the context, skip validation
            return ValidationResult.Success;
        }

        var course = dbContext.Courses.Find(crsResult.CourseId);
        if (course == null)
        {
            return new ValidationResult("Selected course does not exist.");
        }

        if (degree > course.Degree)
        {
            return new ValidationResult($"Degree cannot exceed the maximum of {course.Degree} for the selected course.");
        }

        return ValidationResult.Success;
    }
}