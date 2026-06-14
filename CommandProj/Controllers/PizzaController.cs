using CommandProj.Data;
using CommandProj.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommandProj.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PizzaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PizzaController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/pizza
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pizza>>> GetAll()
        {
            return await _context.Pizzas.ToListAsync();
        }

        // GET /api/pizza/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pizza>> GetById(int id)
        {
            var pizza = await _context.Pizzas.FindAsync(id);

            if (pizza == null)
                return NotFound();

            return pizza;
        }

        // POST /api/pizza
        [HttpPost]
        public async Task<ActionResult<Pizza>> Create(Pizza pizza)
        {
            _context.Pizzas.Add(pizza);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = pizza.Id }, pizza);
        }

        // PUT /api/pizza/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Pizza pizza)
        {
            if (id != pizza.Id)
                return BadRequest();

            _context.Entry(pizza).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE /api/pizza/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pizza = await _context.Pizzas.FindAsync(id);

            if (pizza == null)
                return NotFound();

            _context.Pizzas.Remove(pizza);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
