using System;
using MVC_Krestine.Models;

namespace MVC_Krestine.Repository;

public class DepartmentRepository : IDepartmentRepository
{
    ItiContext context;
    public DepartmentRepository(ItiContext _context)
    {
        context = _context;
    }

    public List<Department> GetAll()
    {
        // var n = context.UserLogins.ToList();
        // foreach (var item in n)
        // {
        //     Console.WriteLine(item.ProviderDisplayName);
        // }
        // System.Console.WriteLine("---------------------------------------------------");
        return context.Departments.ToList();
    }

    public List<Course> GetCourses(int DeptId)
    {
        var courses = context.Courses.Where(c => c.DepartmentId == DeptId).ToList();
        return courses;
    }
    public void Add(Department Dept)
    {
        context.Departments.Add(Dept);
    }
    public Department? GetById(int id)
    {
        return context.Departments.FirstOrDefault(d => d.Id == id);
    }

    public void Update(Department Dept)
    {
        context.Departments.Update(Dept);
    }

    public void Delete(int id)
    {
        var dept = GetById(id);
        if (dept != null)
            context.Departments.Remove(dept);
    }

    public void Save()
    {
        context.SaveChanges();
    }

}
