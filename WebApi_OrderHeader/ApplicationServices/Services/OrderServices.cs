using Microsoft.EntityFrameworkCore;
using WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos;
using WebApi_OrderHeader.ApplicationServices.Services.Contract;
using WebApi_OrderHeader.Models.DomainModels.OrderAggregates;
using WebApi_OrderHeader.Models.Services.Contracts;
//using WebApi_OrderHeader.ApplicationServices.Services.Contract;
//using YourProjectName.Model.Services.Repositories;
namespace WebApi_OrderHeader.ApplicationServices.Services
{
    

   
        public class OrderServices : IOrderService
        {
            private readonly IOrderRepository _orderRepository;

            public OrderServices(IOrderRepository orderRepository)
            {
                _orderRepository = orderRepository;
            }

            // GET: دریافت همه سفارش‌ها
            public async Task<IEnumerable<OrderDto>> GetAllOrderAsync()
            {
                var orders = await _orderRepository.GetAllAsync();
                return orders.Select(o => MapToOrderDto(o));
            }

            // GET: دریافت سفارش با شناسه
            public async Task<OrderDto?> GetOrderByIdAsync(int id)
            {
                var order = await _orderRepository.GetByIdAsync(id);
                return order == null ? null : MapToOrderDto(order);
            }

            // POST: ایجاد سفارش جدید
            public async Task<OrderDto> PostOrderAsync(CreateOrderDto createOrderDto)
            {
                var order = new Order
                {
                    GuidKey = Guid.NewGuid(),
                    OrderDate = createOrderDto.OrderDate,
                    CustomerName = createOrderDto.CustomerName,
                    //TotalAmount = 0,
                    OrderItems = createOrderDto.OrderItems.Select(item => new OrderItem
                    {
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.Quantity * item.UnitPrice
                    }).ToList()
                };

                // محاسبه TotalAmount
               // order.TotalAmount = order.OrderItems.Sum(i => i.TotalPrice);

                var createdOrder = await _orderRepository.PostAsync(order);
                return MapToOrderDto(createdOrder);
            }

            // PUT: ویرایش کامل سفارش
            public async Task<OrderDto?> PutOrderAsync(int id, UpdateOrderDto updateOrderDto)
            {
                var existingOrder = await _orderRepository.GetByIdAsync(id);
                if (existingOrder == null)
                    return null;

                existingOrder.CustomerName = updateOrderDto.CustomerName;
                existingOrder.OrderDate = updateOrderDto.OrderDate;

                // بروزرسانی آیتم‌ها
                existingOrder.OrderItems.Clear();
                foreach (var item in updateOrderDto.OrderItem)
                {
                    existingOrder.OrderItems.Add(new OrderItem
                    {
                        Id = item.Id,
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.Quantity * item.UnitPrice,
                        OrderId = id
                    });
                }

                // محاسبه مجدد TotalAmount
               // existingOrder.TotalAmount = existingOrder.OrderItems.Sum(i => i.TotalPrice);

                var updatedOrder = await _orderRepository.PutAsync(id, existingOrder);
                return updatedOrder == null ? null : MapToOrderDto(updatedOrder);
            }
        public async Task<OrderDto?> PutOrderAsync(UpdateOrderDto updateOrderDto)
        {
            var existingOrder = await _orderRepository.GetByIdAsync(updateOrderDto.Id);
            if (existingOrder == null)
                return null;

            existingOrder.CustomerName = updateOrderDto.CustomerName;
            existingOrder.OrderDate = updateOrderDto.OrderDate;

            // بروزرسانی آیتم‌ها
            existingOrder.OrderItems.Clear();
            foreach (var item in updateOrderDto.OrderItem)
            {
                existingOrder.OrderItems.Add(new OrderItem
                {
                    Id = item.Id,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.Quantity * item.UnitPrice,
                    OrderId = updateOrderDto.Id
                });
            }

            // محاسبه مجدد TotalAmount
            // existingOrder.TotalAmount = existingOrder.OrderItems.Sum(i => i.TotalPrice);

            var updatedOrder = await _orderRepository.PutAsync(existingOrder);
            return updatedOrder == null ? null : MapToOrderDto(updatedOrder);
        }

      

        public async Task<bool> DeleteOrderAsync(DeleteOrderDto deleteOrderDto)
        {
            
                return await _orderRepository.DeleteAsync(deleteOrderDto.Id);
           
            
        }
        // DELETE: حذف سفارش
        public async Task<bool> DeleteOrderAsync(int id)
            {
                return await _orderRepository.DeleteAsync(id);
            }

            // متد کمکی برای نگاشت Order به OrderDto
            private OrderDto MapToOrderDto(Order order)
            {
                return new OrderDto
                {
                    Id = order.Id,
                    GuidKey = order.GuidKey,
                    OrderDate = order.OrderDate,
                    CustomerName = order.CustomerName,
                   // TotalAmount = order.TotalAmount,
                    OrderItems = order.OrderItems.Select(item => new OrderItemDto
                    {
                        Id = item.Id,
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice
                    }).ToList()
                };
            }

       

        
    }
    
}
