// MVC_Krestine/Repository/CrsResultRepository.cs
using Microsoft.EntityFrameworkCore;
using MVC_Krestine.Models;
using System.Collections.Generic;
using System.Linq;

namespace MVC_Krestine.Repository
{
    public class CrsResultRepository : ICrsResultRepository
    {
        private readonly ItiContext _context;

        public CrsResultRepository(ItiContext context)
        {
            _context = context;
        }

        public CrsResult GetById(int id)
        {
            return _context.CrsResults
                .Include(cr => cr.Course)
                .Include(cr => cr.Trainee)
                .FirstOrDefault(cr => cr.Id == id);
        }

        public List<CrsResult> GetAll()
        {
            return _context.CrsResults
                .Include(cr => cr.Course)
                .Include(cr => cr.Trainee)
                .ToList();
        }

        public List<CrsResult> GetByTraineeId(int traineeId)
        {
            return _context.CrsResults
                .Where(cr => cr.TraineeId == traineeId)
                .Include(cr => cr.Course)
                .ToList();
        }

        public CrsResult Add(CrsResult crsResult)
        {
            _context.CrsResults.Add(crsResult);
            _context.SaveChanges();
            return crsResult;
        }

        public void Update(CrsResult crsResult)
        {
            _context.CrsResults.Update(crsResult);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var crsResult = GetById(id);
            if (crsResult != null)
            {
                _context.CrsResults.Remove(crsResult);
                _context.SaveChanges();
            }
        }

        public bool CrsResultExists(int id)
        {
            return _context.CrsResults.Any(e => e.Id == id);
        }

        public List<Course> GetAllCourses()
        {
            return _context.Courses
                .OrderBy(c => c.Title)
                .ToList();
        }

        public Trainee GetTraineeById(int? traineeId)
        {
            if (traineeId == null) return null;
            return _context.Trainees.Find(traineeId);
        }
    }
}