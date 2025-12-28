using System;

namespace MVC_Krestine.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string imageUrl { get; set; } = string.Empty;
    //public DateTime CreatedAt { get; set; } = DateTime.Now;
    //public DateTime UpdatedAt { get; set; } = DateTime.Now;

}
