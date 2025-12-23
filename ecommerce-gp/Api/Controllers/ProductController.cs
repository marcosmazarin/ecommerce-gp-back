using EcommerceGP.Application.DTOs;
using EcommerceGP.Domain.Entities;
using EcommerceGP.Infrastructure.Repositories;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcommerceGP.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // GET: api/product/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> Get(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            return Ok(product.Adapt<ProductDto>());
        }

        // GET: api/product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var products = await _productRepository.GetAllAsync();
            return Ok(products.Adapt<List<ProductDto>>());
        }

        // POST: api/product
        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create([FromBody] ProductDto dto)
        {
            var product = dto.Adapt<Product>();
            product.Id = Guid.NewGuid();
            var created = await _productRepository.CreateAsync(product);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created.Adapt<ProductDto>());
        }

        // PUT: api/product/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDto>> Update(Guid id, [FromBody] ProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            dto.Id = id;
            var updated = await _productRepository.UpdateAsync(dto.Adapt<Product>());
            return Ok(updated.Adapt<ProductDto>());
        }

        // DELETE: api/product/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            await _productRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}