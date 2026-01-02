using System;
using System.ComponentModel.DataAnnotations;

namespace MVC_Krestine.Models;

public class MinDegreeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is int minDegree)
        {
            // Get the Course instance from the validation context
            var course = validationContext.ObjectInstance as Course;

            if (course == null)
            {
                // If for some reason we can't get the Course, skip validation
                return ValidationResult.Success;
            }

            // Validate that MinDegree is less than Degree
            if (minDegree >= course.Degree)
            {
                return new ValidationResult(
                    ErrorMessage ?? $"Minimum Degree ({minDegree}) must be less than Course Degree ({course.Degree})");
            }

            // Optionally: Add your additional constraint of at least 30
            // if (minDegree < 30)
            // {
            //     return new ValidationResult(
            //         ErrorMessage ?? $"Minimum Degree must be at least 30 (Current: {minDegree})");
            // }
        }

        return ValidationResult.Success;
    }
}