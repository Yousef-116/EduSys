using System;

namespace MVC_Krestine.Models;

public class ListGenerator
{
    public List<Product> ProductsList { get; set; } = new List<Product>();

    public ListGenerator()
    {
        // Initialize with some sample products
        ProductsList.Add(new Product { Id = 1, Name = "Product 1", Description = "Description 1", Price = 10.99m, imageUrl = "image1.jpg" });
        ProductsList.Add(new Product { Id = 2, Name = "Product 2", Description = "Description 2", Price = 20.99m, imageUrl = "image2.jpg" });
        ProductsList.Add(new Product { Id = 3, Name = "Product 3", Description = "Description 3", Price = 30.99m, imageUrl = "image3.jpg" });
    }

}
