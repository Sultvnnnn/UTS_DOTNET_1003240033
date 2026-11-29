using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UTS_IF133_1003240033.Data;
using UTS_IF133_1003240033.DTOs;
using UTS_IF133_1003240033.Models;

namespace UTS_IF133_1003240033.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await db.Products.AsNoTracking().ToListAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        return product is null
            ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Produk tidak ditemukan.")
            : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create(CreateProductDto dto, CancellationToken cancellationToken)
    {
        if (await db.Products.AnyAsync(p => p.Code == dto.Code, cancellationToken))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflict", detail: "Code produk sudah digunakan.");

        var product = new Product
        {
            Code = dto.Code,
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock,
            IsActive = dto.IsActive
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([id], cancellationToken);
        if (product is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Produk tidak ditemukan.");

        if (await db.Products.AnyAsync(p => p.Code == dto.Code && p.Id != id, cancellationToken))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Conflict", detail: "Code produk sudah digunakan.");

        product.Code = dto.Code;
        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.IsActive = dto.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([id], cancellationToken);
        if (product is null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Produk tidak ditemukan.");

        db.Products.Remove(product);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
