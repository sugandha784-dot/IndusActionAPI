using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IndusActionAPI.models;

namespace IndusActionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class orderMangsController : ControllerBase
    {
        private readonly ProductContext _context;

        public orderMangsController(ProductContext context)
        {
            _context = context;
        }

        // GET: api/orderMangs
        [HttpGet]
        // public async Task<ActionResult<IEnumerable<orderMang>>> GetOrderMangs()

        public async Task<ActionResult<IEnumerable<orderMang>>> GetOrderMangs([FromQuery] string? Status)
        {

            if (!string.IsNullOrEmpty(Status))
           
               
            return await _context.OrderMangs.Where(o => o.Status == Status).ToListAsync();
            return await _context.OrderMangs.ToListAsync();

        }

        // GET: api/orderMangs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<orderMang>> GetorderMang(int id)
        {
            var orderMang = await _context.OrderMangs.FindAsync(id);

            if (orderMang == null)
            {
                return NotFound();
            }

            return orderMang;
        }

        // PUT: api/orderMangs/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutorderMang(int id, orderMang orderMang)
        {
            if (id != orderMang.Id)
            {
                return BadRequest();
            }

            _context.Entry(orderMang).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            /*  try
             {
                 await _context.SaveChangesAsync();
             }
             catch (DbUpdateConcurrencyException)
             {
                 if (!orderMangExists(id))
                 {
                     return NotFound();
                 }
                 else
                 {
                     throw;
                 }
             }*/

            return NoContent();
        }

        // POST: api/orderMangs
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<orderMang>> PostorderMang(orderMang orderMang)
        {
            _context.OrderMangs.Add(orderMang);
            await _context.SaveChangesAsync();

            //return CreatedAtAction("GetorderMang", new { id = orderMang.Id }, orderMang);
            return CreatedAtAction(nameof(GetorderMang), new { id = orderMang.Id }, orderMang);
        }

        // DELETE: api/orderMangs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteorderMang(int id)
        {
            var orderMang = await _context.OrderMangs.FindAsync(id);
            if (orderMang == null)
            {
                return NotFound();
            }

            _context.OrderMangs.Remove(orderMang);
            await _context.SaveChangesAsync();

            return NoContent();
        }

       /* private bool orderMangExists(int id)
        {
            return _context.OrderMangs.Any(e => e.Id == id);
        }*/
    }
}
