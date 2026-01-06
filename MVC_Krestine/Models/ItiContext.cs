using System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MVC_Krestine.Models;

public class ItiContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Trainee> Trainees { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<CrsResult> CrsResults { get; set; }

    public ItiContext() : base()
    {
    }
    public ItiContext(DbContextOptions<ItiContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // For MySQL using Pomelo provider
            optionsBuilder.UseMySql("your_connection_string_here",
                ServerVersion.AutoDetect("your_connection_string_here"));
        }
    }
    // public ItiContext(DbContextOptions<ItiContext> options)
    //         : base(options)
    // {
    // }

}


// protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// {
//     optionsBuilder.UseSqlServer("Server=.;Database=ItiDB;Trusted_Connection=True;Encrypt=False;");
// }


