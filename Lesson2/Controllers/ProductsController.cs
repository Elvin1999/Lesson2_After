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
                Price=850,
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
        [HttpGet("{id:int}", Name = "GetProductById")]   //routing constraint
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

        //GET: api/products/category/phone
        [HttpGet("category/{category}")]
        public ActionResult<List<Product>> GetByCategory(string category)
        {
            IEnumerable<Product> query = _products;
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(product =>
                    product.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            if (query.Count() == 0)
            {
                return NotFound(new
                {
                    message = $"Products were not found with category : {category}"
                });
            }
            return Ok(query);
        }

        //GET: api/products/filter?min=100&max=500
        [HttpGet("filter")]
        public ActionResult<List<Product>> FilterByPrice(
            [FromQuery] decimal? min,
            [FromQuery] decimal? max
            )
        {
            if (min.HasValue && min < 0)
            {
                return BadRequest(new
                {
                    message = "Minimum price can not be negative"
                });
            }

            if (max.HasValue && max < 0)
            {
                return BadRequest(new
                {
                    message = "Maximum price can not be negative"
                });
            }

            if (min.HasValue &&
               max.HasValue &&
               min > max)
            {
                return BadRequest(new
                {
                    message = "Minimum value can not be greater than maximum"
                });
            }

            IEnumerable<Product> query = _products;

            if (min.HasValue)
            {
                query = query.Where(p => p.Price >= min);
            }

            if (max.HasValue)
            {
                query = query.Where(p => p.Price <= max);
            }

            return Ok(query);

        }


        //POST: api/products
        [HttpPost]
        public ActionResult<Product> Create(
           [FromBody] Product product
            )
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                return BadRequest(new
                {
                    message = "Product name can not be empty"
                });
            }

            if (string.IsNullOrWhiteSpace(product.Category))
            {
                return BadRequest(new
                {
                    message = "Product category can not be empty"
                });
            }

            if (product.Price <= 0)
            {
                return BadRequest(new
                {
                    message = "Price must be greater than 0"
                });
            }

            if (product.Stock < 0)
            {
                return BadRequest(new
                {
                    message = "Stock must be positive"
                });
            }

            var latestId = _products.Max(p => p.Id);

            var createdProduct = product;
            createdProduct.Id = latestId + 1;

            _products.Add(createdProduct);

            //return Ok(createdProduct);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    id = createdProduct.Id
                },
                createdProduct);

            //return CreatedAtRoute(
            //    "GetProductById",
            //    new
            //    {
            //        id = createdProduct.Id
            //    },
            //    createdProduct);
        }

        //PUT: api/products/3
        [HttpPut("{id:int}")]
        public IActionResult Update(
            int id,
            [FromBody] Product product)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Id is invalid"
                });
            }

            var updated = _products.FirstOrDefault(p => p.Id == id);
            if (updated == null)
            {
                return NotFound(new
                {
                    message = $"Product was not found with ID : {id}"
                });
            }
            else
            {
                updated.Price = product.Price;
                updated.Stock = product.Stock;
                updated.Name = product.Name;
                updated.Category = product.Category;
                updated.IsActive = product.IsActive;
                return NoContent();
            }
        }

        //PATCH: api/products/2/stock?stock=100
        [HttpPatch("{id:int}/stock")]
        public IActionResult UpdateStock(int id,
            [FromQuery]int stock
            )
        {
            if (stock < 0)
            {
                return BadRequest(new
                {
                    message = "Stock can not be negative"
                });
            }

            var updated = _products.FirstOrDefault(p => p.Id == id);
            if (updated == null)
            {
                return NotFound(new
                {
                    message = $"Product was not found with ID : {id}"
                });
            }


            updated.Stock = stock;

            return Ok(new
            {
                message = "Product stock updated successfully",
                updated
            });
        }
    }
}
