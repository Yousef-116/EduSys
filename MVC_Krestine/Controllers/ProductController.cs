using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using MVC_Krestine.Models;

namespace MVC_Krestine.Controllers
{
    public class ProductController : Controller
    {
        public ListGenerator listGenerator = new ListGenerator();
        // GET: ProductController
        public IActionResult GetAllProducts()
        {
            //listGenerator.ProductsList
            return View("GetAllProducts", listGenerator.ProductsList);

        }
        public IActionResult Details(int id)
        {
            var product = listGenerator.ProductsList.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            ViewData["msg"] = "here is your product details:";
            ViewData["date"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            ViewData["number"] = new Random().Next(1, 100);

            return View("Details", product);
        }
    }
}
