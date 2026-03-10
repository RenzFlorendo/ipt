using System.Collections.Generic;
using InventorySystem.Models;
using System.Web.Mvc;

namespace InventorySystem.Controllers
{
    public class InventoryController : Controller
    {
        public ActionResult Index()
        {
            var products = new List<Product>()
            {
                new Product { ProductCode="A1", ProductName="Mouse", Quantity=15, Price=500 },
                new Product { ProductCode="A2", ProductName="Keyboard", Quantity=8, Price=1500 },
                new Product { ProductCode="A3", ProductName="Flash Drive", Quantity=25, Price=300 },
                new Product { ProductCode="A4", ProductName="Laptop", Quantity=5, Price=30000 }
            };

            return View(products);
        }
    }
}