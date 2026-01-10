using System;
using Microsoft.EntityFrameworkCore;
using MVC_Krestine.Models;
using MVC_Krestine.ViewModels;

namespace MVC_Krestine.Repository;

public class TraineeRepository : ITraineeRepository
{
    ItiContext context;
    public TraineeRepository(ItiContext _context)
    {
        context = _context;
    }


    public List<Trainee> GetAll()
    {
        return context.Trainees.Include(e => e.Department).OrderBy(e => e.Name).ToList();
    }
    public void Add(Trainee trainee)
    {
        context.Trainees.Add(trainee);
    }
    public Trainee? GetById(int id)
    {
        return context.Trainees.FirstOrDefault(e => e.Id == id);
    }

    public TraineeDetailsViewModel GetDetails(int id)
    {
        var trainee = context.Trainees
            .Include(e => e.Department)
            .FirstOrDefault(e => e.Id == id);

        if (trainee == null)
            throw new KeyNotFoundException("Trainee not found");


        // Fetch results - .ToList() will return an empty list, not null, 
        // but we ensure it matches the ViewModel property name exactly.
        var courseResults = context.CrsResults
            .Where(tc => tc.TraineeId == id)
            .Select(tc => new TraineeCourseResultViewModel
            {
                CourseResultsId = tc.Id,
                CourseTitle = tc.Course!.Title,
                TraineeDegree = tc.Degree,
                MinDegree = tc.Course.MinDegree,
                TotalDegree = tc.Course.Degree
            }).ToList();

        return new TraineeDetailsViewModel
        {
            TraineeId = trainee.Id,
            Name = trainee.Name,
            Grade = trainee.Grade,
            Address = trainee.Address,
            ImageUrl = trainee.ImageUrl,
            DepartmentName = trainee.Department?.Name ?? "N/A",
            CourseResults = courseResults // Ensure this name matches your View
        };
    }

    public void Update(Trainee trainee)
    {
        context.Trainees.Update(trainee);
    }

    public void Delete(int id)
    {
        var trainee = GetById(id);
        if (trainee != null)
            context.Trainees.Remove(trainee);
    }

    public void Save()
    {
        context.SaveChanges();
    }

}
