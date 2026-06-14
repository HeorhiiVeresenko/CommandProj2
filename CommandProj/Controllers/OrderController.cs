using CommandProj.Data;
using CommandProj.DTOs.Orders;
using CommandProj.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommandProj.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/order
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAll()
        {
            var orders = await _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Pizza)
                .ToListAsync();

            var result = orders.Select(o => new
            {
                o.Id,
                o.UserId,
                o.TotalPrice,
                o.Status,
                Items = o.Items.Select(i => new
                {
                    i.PizzaId,
                    PizzaName = i.Pizza?.Name ?? "Unknown Pizza",
                    i.Count
                })
            });

            return Ok(result);
        }

        // GET /api/order/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Pizza)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            var result = new
            {
                order.Id,
                order.UserId,
                order.TotalPrice,
                order.Status,
                Items = order.Items.Select(i => new
                {
                    i.PizzaId,
                    PizzaName = i.Pizza?.Name ?? "Unknown Pizza",
                    i.Count
                })
            };

            return Ok(result);
        }

        // POST /api/order
        [HttpPost]
        public async Task<ActionResult> Create(CreateOrderDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return BadRequest("Order items list cannot be empty.");

            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                return BadRequest($"User with ID {dto.UserId} not found.");

            decimal calculatedTotal = 0;
            var orderItems = new List<OrderItem>();

            foreach (var itemDto in dto.Items)
            {
                if (itemDto.Count <= 0)
                    return BadRequest("Pizza count must be greater than 0.");

                var pizza = await _context.Pizzas.FindAsync(itemDto.PizzaId);
                if (pizza == null)
                    return BadRequest($"Pizza with ID {itemDto.PizzaId} not found.");

                calculatedTotal += pizza.Price * itemDto.Count;

                orderItems.Add(new OrderItem
                {
                    PizzaId = itemDto.PizzaId,
                    Count = itemDto.Count
                });
            }

            var order = new Order
            {
                UserId = dto.UserId,
                TotalPrice = calculatedTotal,
                Status = OrderStatuses.Created,
                Items = orderItems
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = order.Id },
                new { id = order.Id, message = "Order created successfully" });
        }

        // PUT /api/order/5/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto dto)
        {
            if (!OrderStatuses.IsValid(dto.Status))
                return BadRequest($"Invalid status. Allowed: {string.Join(", ", OrderStatuses.All)}.");

            return await SetStatus(id, dto.Status);
        }

        // PUT /api/order/5/status/paid
        [HttpPut("{id}/status/paid")]
        public async Task<IActionResult> SetStatusPaid(int id) => await SetStatus(id, OrderStatuses.Paid);

        // PUT /api/order/5/status/delivered
        [HttpPut("{id}/status/delivered")]
        public async Task<IActionResult> SetStatusDelivered(int id) => await SetStatus(id, OrderStatuses.Delivered);

        // PUT /api/order/5/status/cancel
        [HttpPut("{id}/status/cancel")]
        public async Task<IActionResult> SetStatusCancelled(int id) => await SetStatus(id, OrderStatuses.Cancelled);

        // DELETE /api/order/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<IActionResult> SetStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
