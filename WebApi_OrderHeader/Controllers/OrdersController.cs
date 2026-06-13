using Microsoft.AspNetCore.Mvc;
using WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos;
using WebApi_OrderHeader.ApplicationServices.Services.Contract;


namespace YourProjectName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(new { success = true, data = orders });
        }

        // GET: api/Orders/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
            {
                return NotFound(new { success = false, message = $"سفارش با شناسه {id} یافت نشد." });
            }

            return Ok(new { success = true, data = order });
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<IActionResult> PostOrder([FromBody] CreateOrderDto createOrderDto)
        {
            if (createOrderDto == null)
            {
                return BadRequest(new { success = false, message = "اطلاعات سفارش ارسال نشده است." });
            }

            // اعتبارسنجی خودکار توسط FluentValidation انجام می‌شود
            // اگر خطایی وجود داشته باشد، ModelState پر می‌شود
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { success = false, message = "اطلاعات نامعتبر", errors = errors });
            }

            try
            {
                var createdOrder = await _orderService.PostOrderAsync(createOrderDto);
                return Ok(new { success = true, message = "سفارش با موفقیت ایجاد شد", data = createdOrder });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطا در ایجاد سفارش", error = ex.Message });
            }
        }

        // PUT: api/Orders/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, [FromBody] UpdateOrderDto updateOrderDto)
        {
            if (updateOrderDto == null)
            {
                return BadRequest(new { success = false, message = "اطلاعات سفارش ارسال نشده است." });
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { success = false, message = "اطلاعات نامعتبر", errors = errors });
            }

            var updatedOrder = await _orderService.PutOrderAsync(id, updateOrderDto);

            if (updatedOrder == null)
            {
                return NotFound(new { success = false, message = $"سفارش با شناسه {id} یافت نشد." });
            }

            return Ok(new { success = true, message = "سفارش با موفقیت بروزرسانی شد", data = updatedOrder });
        }

        // DELETE: api/Orders/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var deleted = await _orderService.DeleteOrderAsync(id);

            if (!deleted)
            {
                return NotFound(new { success = false, message = $"سفارش با شناسه {id} یافت نشد." });
            }

            return Ok(new { success = true, message = "سفارش با موفقیت حذف شد" });
        }
    }
}