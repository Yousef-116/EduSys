// MVC_Krestine/Repository/IInstructorRepository.cs
using MVC_Krestine.Models;
using System.Collections.Generic;

namespace MVC_Krestine.Repository
{
    public interface IInstructorRepository
    {
        Instructor GetById(int id);
        List<Instructor> GetAll();
        List<Instructor> GetAllWithDetails(); // Includes Department and Course
        Instructor Add(Instructor instructor);
        Instructor Update(Instructor instructor);
        void Delete(int id);
        bool InstructorExists(int id);
    }
}