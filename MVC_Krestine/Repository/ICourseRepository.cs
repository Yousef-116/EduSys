using System;
using MVC_Krestine.Models;

namespace MVC_Krestine.Repository;

public interface ICourseRepository
{
    public List<Course> GetAll();

    public List<Course> GetByDept(int DeptId);
    public void Add(Course course);
    public Course? GetById(int id);


    public void Update(Course trainee);

    public void Delete(int id);

    public void Save();
}
