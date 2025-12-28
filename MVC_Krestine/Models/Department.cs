using System;
using System.ComponentModel.DataAnnotations;

namespace MVC_Krestine.Models;

public class Department
{
    public int Id { get; set; }

    public string? discription { get; set; }
    [Required]
    [UniqueValue]
    [MaxLength(50)]
    [MinLength(3)]
    public string Name { get; set; }
    [Required]
    [UniqueValue]
    [MaxLength(50)]
    [MinLength(3)]
    public string Manager { get; set; }
}
