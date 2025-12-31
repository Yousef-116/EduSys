using System;
using Microsoft.EntityFrameworkCore;
using MVC_Krestine.Models;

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
