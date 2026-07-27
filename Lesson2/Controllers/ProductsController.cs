using Lesson2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Lesson2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly static List<Product> _products = new List<Product>
        {
            new Product
            {
                Id=1,
                Name="Macbook Pro",
                Category="laptop",
                Price=3200,
                Stock=5,
                IsActive=true
            },
            new Product
            {
                Id=2,
                Name="Galaxy S26",
                Category="phone",
                Price=1800,
                Stock=12,
                IsActive=true
            },
            new Product
            {
                Id=3,
                Name="Gaming Mouse",
                Category="accessory",
                Price=120,
                Stock=25,
                IsActive=true
            },
            new Product
            {
                Id=4,
                Name="Asus ROG Strix",
                Category="laptop",
                Price=12000,
                Stock=0,
                IsActive=false
            },
        };

        //GET api/products
        [HttpGet]
        public ActionResult<List<Product>> GetAll()
        {
            var products = _products;
            return Ok(products);
        }


        //GET api/products/3    //routing params
        [HttpGet("{id:int}")]   //routing constraint
        public ActionResult<Product> GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null)
            {
                return NotFound($"Product was not found with this ID : {id}");
            }
            return Ok(product);
        }

        //GET api/products/search?name=mouse&category=accessory
        [HttpGet("search")]
        public ActionResult<List<Product>> Search(
            [FromQuery] string? name,
            [FromQuery] string? category
            )
        {
            IEnumerable<Product> query = _products;
            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(product =>
                    product.Name.Contains(name, StringComparison.OrdinalIgnoreCase
                ));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(product =>
                product.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(query);
        }
    }
}
