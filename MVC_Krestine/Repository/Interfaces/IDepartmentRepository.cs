using System;
using MVC_Krestine.Models;

namespace MVC_Krestine.Repository;

public interface IDepartmentRepository
{
    public List<Department> GetAll();

    public List<Course> GetCourses(int DeptId);
    public void Add(Department Dept);
    public Department? GetById(int id);
    public void Update(Department Dept);
    public void Delete(int id);
    public void Save();
}
