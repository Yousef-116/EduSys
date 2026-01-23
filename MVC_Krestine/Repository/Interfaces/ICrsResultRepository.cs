// MVC_Krestine/Repository/ICrsResultRepository.cs
using MVC_Krestine.Models;
using System.Collections.Generic;

namespace MVC_Krestine.Repository
{
    public interface ICrsResultRepository
    {
        CrsResult GetById(int id);
        List<CrsResult> GetAll();
        List<CrsResult> GetByTraineeId(int traineeId);
        CrsResult Add(CrsResult crsResult);
        void Update(CrsResult crsResult);
        void Delete(int id);
        bool CrsResultExists(int id);
        List<Course> GetAllCourses();
        Trainee GetTraineeById(int? traineeId);
    }
}