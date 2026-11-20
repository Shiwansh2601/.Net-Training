using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProductService.Models;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        [HttpGet] // using this we can get data on browser
        [Route("getProduct")]   // for making URL....  it is meant for routing ...
        public ActionResult GetProductList()
        {
            return Ok("This is Product .....");
        }



        [HttpPost] // using this we can post data on browser
        [Route("addProduct")]   // for making URL....  it is meant for routing ...
        public ActionResult PostEmployeeList(Product product)
        {
            // save ke liye yha logic...
            return Ok(product);
        }


        // 1. GET: Get a product by ID
        [HttpGet]
        [Route("getProduct/{id}")]
        public ActionResult GetProductById(int id)
        {
            // Logic to find product by ID
            return Ok("Product ID: " + id);
        }


        // 2. PUT: Update an existing product
        [HttpPut]
        [Route("updateProduct/{id}")]
        public ActionResult UpdateProduct(int id, Product product)
        {
            // Logic to update the existing product
            return Ok(product);
        }


        // 3. DELETE: Delete a product by ID
        [HttpDelete]
        [Route("deleteProduct/{id}")]
        public ActionResult DeleteProduct(int id)
        {
            // Logic to delete product by ID
            return Ok("Product deleted with ID: " + id);
        }
    }
}