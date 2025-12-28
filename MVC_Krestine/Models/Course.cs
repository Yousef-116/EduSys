using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_Krestine.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int Degree { get; set; }
    public int MinDegree { get; set; }
    public int Hours { get; set; }

    [ForeignKey("Department")]
    public int DepartmentId { get; set; }
    public Department Department { get; set; }
}
