using System;
using Microsoft.EntityFrameworkCore;
using MVC_Krestine.Models;

namespace MVC_Krestine.Repository;

public class CourseRepository : ICourseRepository
{
    private readonly ItiContext context;

    public CourseRepository(ItiContext _context)
    {
        context = _context;
    }

    public List<Course> GetAll()
    {
        var courses = context.Courses.Include(c => c.Department).ToList();
        return courses;
    }

    public List<Course> GetByDept(int DeptId)
    {
        var courses = context.Courses.Where(c => c.DepartmentId == DeptId).ToList();
        return courses;
    }

    public Course? GetById(int id)
    {
        return context.Courses.FirstOrDefault(c => c.Id == id);
    }

    public void Add(Course course)
    {
        context.Courses.Add(course);
    }

    public void Update(Course trainee)
    {
        context.Courses.Update(trainee);
    }

    public void Delete(int id)
    {
        var course = GetById(id);
        if (course != null)
            context.Courses.Remove(course);
    }

    public void Save()
    {
        context.SaveChanges();
    }

}
