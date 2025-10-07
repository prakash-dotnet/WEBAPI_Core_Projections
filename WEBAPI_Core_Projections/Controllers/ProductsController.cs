using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using WEBAPI_Core_Projections.Models;
using WEBAPI_Core_Projections.Repositories;

namespace WEBAPI_Core_Projections.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IProductRepository _repository;

        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        // Example 1: Basic LINQ Projection (Anonymous Type)
        [HttpGet("projection-linq")]
        public IActionResult GetProductsUsingLinqProjection()
        {
            var products = _repository.GetAll()
                .Select(p => new
                {
                    ProductName = p.Name,
                    ProductPrice = p.Price
                });

            return Ok(products);
        }

        // Example 2: Projection using DTO
        [HttpGet("projection-dto")]
        public IActionResult GetProductsUsingDto()
        {
            var productDtos = _repository.GetAll()
                .Select(p => new ProductDto
                {
                    Name = p.Name,
                    Price = p.Price
                });

            return Ok(productDtos);
        }

        // Example 3: Projection with filtering
        [HttpGet("projection-filter")]
        public IActionResult GetFilteredProjection()
        {
            var result = _repository.GetAll()
                .Where(p => p.Price > 1000)
                .Select(p => new ProductDto
                {
                    Name = p.Name,
                    Price = p.Price
                });

            return Ok(result);
        }
    }
}
