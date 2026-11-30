using Microsoft.AspNetCore.Mvc;
using EShopService.Models;

namespace EShopService.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    private static List<Product> products = new();
    private static int nextId = 1;

    [HttpGet]
    public ActionResult<List<Product>> GetAll()
    {
        return Ok(products.Where(p => !p.Deleted).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = products.FirstOrDefault(
            p => p.Id == id && !p.Deleted);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Create(Product product)
    {
        if (product.Price != Math.Round(product.Price, 2) ||
            Math.Abs(product.Price) > 99999999.99m)
        {
            return BadRequest("Nieprawidłowa cena produktu.");
        }

        product.Id = nextId++;
        product.CreatedAt = DateTime.UtcNow;
        product.Deleted = false;

        products.Add(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Product product)
    {
        var existingProduct = products.FirstOrDefault(
            p => p.Id == id && !p.Deleted);

        if (existingProduct == null)
        {
            return NotFound();
        }

        if (product.Price != Math.Round(product.Price, 2) ||
            Math.Abs(product.Price) > 99999999.99m)
        {
            return BadRequest("Nieprawidłowa cena produktu.");
        }

        existingProduct.Name = product.Name;
        existingProduct.Ean = product.Ean;
        existingProduct.Price = product.Price;
        existingProduct.Stock = product.Stock;
        existingProduct.Sku = product.Sku;
        existingProduct.Category = product.Category;
        existingProduct.UpdatedAt = DateTime.UtcNow;
        existingProduct.UpdatedBy = product.UpdatedBy;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = products.FirstOrDefault(
            p => p.Id == id && !p.Deleted);

        if (product == null)
        {
            return NotFound();
        }

        product.Deleted = true;
        product.UpdatedAt = DateTime.UtcNow;

        return NoContent();
    }

}