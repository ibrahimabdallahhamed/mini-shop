using Microsoft.AspNetCore.Mvc;
using shop.Models;

namespace shop.Controllers;

public class ProductsController : Controller
{
    private List<Product> Products = new List<Product>
    {
        new Product { Id = 1, Name = "Product 1", Price = 10.99m, Category = "Category 1", Description = "This is the description for Product 1." },
        new Product { Id = 2, Name = "Product 2", Price = 19.99m, Category = "Category 2", Description = "This is the description for Product 2." },
        new Product { Id = 3, Name = "Product 3", Price = 5.99m, Category = "Category 3", Description = "This is the description for Product 3." },
        new Product { Id = 4, Name = "Product 4", Price = 15.49m, Category = "Category 4", Description = "This is the description for Product 4." },
        new Product { Id = 5, Name = "Product 5", Price = 25.00m, Category = "Category 5", Description = "This is the description for Product 5." }
    };

    // GET: /Products
    public ActionResult Index(string? search)
    {
        if (search != null)
        {
            Products = Products.FindAll(p => p.Category.Contains(search, StringComparison.OrdinalIgnoreCase));

        }
        return View(Products);
    }
    public ActionResult Details(int id)
    {
        var product = Products.Find(p => p.Id == id);

        return View(product);
    }
}
