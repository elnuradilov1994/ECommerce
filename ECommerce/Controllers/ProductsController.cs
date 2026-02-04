using ECommerce.DAL;
using ECommerce.Entities;
using ECommerce.Entities.Dtos.Brand;
using ECommerce.Entities.Dtos.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace ECommerce.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ECommerceDbContext _context;

        public ProductsController(ECommerceDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            return Ok(await _context.Products.ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBrands()
        {
            return Ok(await _context.Brands.ToListAsync());
        }

        [HttpGet]

        public async Task<IActionResult> GetProductById(int id)
        {
            return Ok(await _context.Products.FirstOrDefaultAsync());
        }

        [HttpGet]

        public async Task<IActionResult> GetBrandById(int id)
        {
            return Ok(await _context.Brands.FirstOrDefaultAsync());
        }


        [HttpPost]

        public async Task<IActionResult> CreateProduct(CreateProductDto productDto)
        {
            Product product = new Product()
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                BrandID = productDto.BrandID
            };
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return Ok();
        }


        [HttpPost]

        public async Task<IActionResult> CreateBrand(CreateBrandDto brandDto)
        {
            Brand brand = new Brand()
            {
                Name = brandDto.Name,
                Description = brandDto.Description,
                
            };
            await _context.Brands.AddAsync(brand);
            await _context.SaveChangesAsync();
            return Ok();
        }



        [HttpDelete]

        public async Task<IActionResult> DeleteBrand(int id)
        {
            var deletedBrand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == id);
            _context.Brands.Remove(deletedBrand);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete]

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deletedProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            _context.Products.Remove(deletedProduct);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateProductDto)
        {
            var updatedProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            updatedProduct.Name = updateProductDto.Name;
            updatedProduct.Description = updateProductDto.Description;
            updatedProduct.Price = updateProductDto.Price;
            updatedProduct.BrandID = updateProductDto.BrandID;
            _context.Products.Update(updatedProduct);
            await _context.SaveChangesAsync();
            return Ok();
        }


        [HttpPut]
        public async Task<IActionResult> UpdateBrand(int id, UpdateBrandDto brandDto)
        {
            var updatedBrand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == id);
            updatedBrand.Name = updatedBrand.Name;
            updatedBrand.Description = updatedBrand.Description;
            _context.Brands.Update(updatedBrand);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
