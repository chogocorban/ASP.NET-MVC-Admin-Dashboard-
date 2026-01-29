using AdminDashboard_UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdminDashboard_UI.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult AddProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddProductItem(string productname, string description, decimal price, string color)
        {
            var newProduct = new Products
            {
                ProductName = productname,
                Description = description,
                Price = price,
                Color = color
            };
            _context.Products.Add(newProduct);
            _context.SaveChanges();
            return RedirectToAction("Dashboard", "Home");

        }

        public IActionResult DeleteProduct(int productid) 
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productid);
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Dashboard", "Home");
        }

        public IActionResult EditProduct(int productid) 
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productid);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(int productid, string productname, string description, decimal price, string color)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productid);
            if (product == null)
            {
                return NotFound();
            }

            product.ProductName = productname;
            product.Description = description;
            product.Price = price;
            product.Color = color;

            _context.SaveChanges();
            return RedirectToAction("Dashboard", "Home");
        }
    }
}
