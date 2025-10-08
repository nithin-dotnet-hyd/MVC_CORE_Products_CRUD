using Microsoft.AspNetCore.Mvc;
using MVC_CORE_Products_CRUD.Models;
using MVC_CORE_Products_CRUD.Services;

namespace MVC_CORE_Products_CRUD.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductServices _services;

        public ProductController(ProductServices services)
        {
            _services = services;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddNewProduct()
        {
            return View();
        }

        [HttpPost]
        
        public IActionResult AddNewProduct(Product product)
        {
            _services.AddNewProduct(product);
            return RedirectToAction(nameof(DisplayAllProducts));
        }

        [HttpGet]
        public IActionResult DisplayAllProducts()
        {
            return View(_services.DisplayAllProducts());
        }

        [HttpGet]
        public IActionResult UpdateProduct(int? id)
        {
            if (!id.HasValue)
                return View((Product?)null);

            var product = _services.DisplayProductById(id.Value);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        
        public IActionResult UpdateProduct(int id, Product product)
        {
            if (!ModelState.IsValid)
                return View(product);

            var existing = _services.DisplayProductById(id);
            if (existing == null)
                return NotFound();

            _services.UpdateProduct(id, product);
            return RedirectToAction(nameof(DisplayAllProducts));
        }

        [HttpGet]
        public IActionResult DeleteProduct(int? id)
        {
            if (!id.HasValue)
                return View((Product?)null);

            var product = _services.DisplayProductById(id.Value);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("DeleteProduct")]
       
        public IActionResult DeleteProductConfirmed(int id)
        {
            var existing = _services.DisplayProductById(id);
            if (existing == null)
                return NotFound();

            _services.DeleteProduct(id);
            return RedirectToAction(nameof(DisplayAllProducts));
        }

        [HttpGet]
        public IActionResult DisplayProductById(int? id)
        {
            if (!id.HasValue)
                return View((Product?)null);

            var product = _services.DisplayProductById(id.Value);
            if (product == null)
            {
                ViewBag.Message = $"No product found with ID {id.Value}.";
                return View((Product?)null);
            }

            return View(product);
        }
    }
}
