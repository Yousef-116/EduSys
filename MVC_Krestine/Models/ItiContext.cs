using System;
using Microsoft.EntityFrameworkCore;

namespace MVC_Krestine.Models;

public class ItiContext : DbContext   // PascalCase
{
    public DbSet<Trainee> Trainees { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<CrsResult> CrsResults { get; set; }

    public ItiContext(DbContextOptions<ItiContext> options)
            : base(options)
    {
    }

}


// protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// {
//     optionsBuilder.UseSqlServer("Server=.;Database=ItiDB;Trusted_Connection=True;Encrypt=False;");
// }


