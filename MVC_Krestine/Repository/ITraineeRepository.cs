using System;
using MVC_Krestine.Models;

namespace MVC_Krestine.Repository;

public interface ITraineeRepository
{

    public List<Trainee> GetAll();
    public void Add(Trainee trainee);
    public Trainee? GetById(int id);

    public void Update(Trainee trainee);

    public void Delete(int id);

    public void Save();
}
