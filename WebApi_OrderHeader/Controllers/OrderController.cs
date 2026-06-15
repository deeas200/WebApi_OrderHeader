using Microsoft.AspNetCore.Mvc;
using WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos;
using WebApi_OrderHeader.ApplicationServices.Services.Contract;
using WebApi_OrderHeader.Models.DomainModels.OrderAggregates;


namespace YourProjectName.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/Order
        [HttpGet]
        public async Task<IActionResult> GetAllOrder()
        {
            try
            {
                var orders = await _orderService.GetAllOrderAsync();
               
                if (orders.Count()==0)
                {
                    return NotFound(new { success = false, message = $"هیچ سفارشی یافت نشد!" });
                }
                return Ok(new { success = true, data = orders });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطا در خواندن سفارش ها", error = ex.Message });
            }

        }

        // GET: api/Order/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);

                if (order == null)
                {
                    return NotFound(new { success = false, message = $"سفارش با شناسه {id} یافت نشد." });
                }

                return Ok(new { success = true, data = order });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطا در خواندن سفارش ", error = ex.Message });
            }

        }

        // POST: api/Order
        [HttpPost]
        public async Task<IActionResult> PostOrder([FromBody] CreateOrderDto createOrderDto)
        {
            try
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


                var createdOrder = await _orderService.PostOrderAsync(createOrderDto);
                return Ok(new { success = true, message = "سفارش با موفقیت ایجاد شد", data = createdOrder });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطا در ایجاد سفارش", error = ex.Message });
            }
        }

        // PUT: api/Order
        [HttpPut]
        public async Task<IActionResult> PutOrder(UpdateOrderDto updateOrderDto)
        {
            try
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

                var updatedOrder = await _orderService.PutOrderAsync(updateOrderDto);

                if (updatedOrder == null)
                {
                    return NotFound(new { success = false, message = $"سفارش با شناسه {updateOrderDto.Id} یافت نشد." });
                }

                return Ok(new { success = true, message = "سفارش با موفقیت بروزرسانی شد", data = updatedOrder });


            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطا در به روز رسانی سفارش", error = ex.Message });
            }
        }

        // PUT: api/Order/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, [FromBody] UpdateOrderDto updateOrderDto)
        {
            try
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
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطا در به روز رسانی سفارش", error = ex.Message });
            }
        }

        // DELETE: api/Orders

        [HttpDelete]
        public async Task<IActionResult> DeleteOrder(DeleteOrderDto deleteOrderDto)
        {
            try
            {
                var deleted = await _orderService.DeleteOrderAsync(deleteOrderDto);

                if (!deleted)
                {
                    return NotFound(new { success = false, message = $"سفارش با شناسه {deleteOrderDto.Id} یافت نشد." });
                }

                return Ok(new { success = true, message = "سفارش با موفقیت حذف شد" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطا در حذف سفارش", error = ex.Message });
            }

        }

        // DELETE: api/Orders/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            try
            {
                var deleted = await _orderService.DeleteOrderAsync(id);

                if (!deleted)
                {
                    return NotFound(new { success = false, message = $"سفارش با شناسه {id} یافت نشد." });
                }

                return Ok(new { success = true, message = "سفارش با موفقیت حذف شد" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "خطا در حذف سفارش", error = ex.Message });
            }


        }

       
    }
}