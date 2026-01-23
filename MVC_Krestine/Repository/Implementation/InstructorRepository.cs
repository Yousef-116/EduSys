// MVC_Krestine/Repository/InstructorRepository.cs
using Microsoft.EntityFrameworkCore;
using MVC_Krestine.Models;
using System.Collections.Generic;
using System.Linq;

namespace MVC_Krestine.Repository
{
    public class InstructorRepository : IInstructorRepository
    {
        private readonly ItiContext _context;

        public InstructorRepository(ItiContext context)
        {
            _context = context;
        }

        public Instructor GetById(int id)
        {
            return _context.Instructors.Find(id);
        }

        public List<Instructor> GetAll()
        {
            return _context.Instructors.ToList();
        }

        public List<Instructor> GetAllWithDetails()
        {
            return _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Course)
                .ToList();
        }

        public Instructor Add(Instructor instructor)
        {
            _context.Instructors.Add(instructor);
            _context.SaveChanges();
            return instructor;
        }

        public Instructor Update(Instructor instructor)
        {
            _context.Instructors.Update(instructor);
            _context.SaveChanges();
            return instructor;
        }

        public void Delete(int id)
        {
            var instructor = GetById(id);
            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
                _context.SaveChanges();
            }
        }

        public bool InstructorExists(int id)
        {
            return _context.Instructors.Any(e => e.Id == id);
        }
    }
}