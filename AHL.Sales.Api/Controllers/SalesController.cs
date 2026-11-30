using AHL.Sales.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using AHL.Sales.Api.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using AHL.Sales.Api.Data;

namespace AHL.Sales.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : Controller
    {
        private readonly SalesDbContext _context;
        public SalesController(SalesDbContext context)
        {
            _context = context;
        }

        //GET: api/sales
        [HttpGet]
        public async Task<IActionResult> GetSales()
        {
            var sales = await _context.Sales.ToListAsync();
            return Ok(sales);
        }

        //GET: api/sales/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSale(int id)
        {
            var sale = await _context.Sales.FirstOrDefaultAsync(s => s.Id == id);
            if (sale == null)
            {
                return NotFound();
            }
            return Ok(sale);
        }

        //POST: api/sales
        [HttpPost]
        public async Task<IActionResult> CreateSale(CreateSaleDto dto)
        {
            var sale = new Sale
            {
                ProductName = dto.ProductName,
                Amount = dto.Amount,
                SaleDate = DateTime.UtcNow
            };
            await _context.Sales.AddAsync(sale);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSale), new { id = sale.Id }, sale);
        }

        //PUT: api/sales/{id}  
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSale(int id, CreateSaleDto dto)
        {
            var sale = await _context.Sales.FirstOrDefaultAsync(s => s.Id == id);
            if (sale == null)
            {
                return NotFound();
            }

            sale.ProductName = dto.ProductName;
            sale.Amount = dto.Amount;

            await _context.SaveChangesAsync();

            return Ok(sale);
        }

        //DELETE: api/sales/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSale(int id)
        {
            var sale = await _context.Sales.FirstOrDefaultAsync(s => s.Id == id);
            if (sale == null)
            {
                return NotFound();
            }
            _context.Sales.Remove(sale);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
