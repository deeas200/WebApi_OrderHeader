
using WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos;
namespace WebApi_OrderHeader.ApplicationServices.Services.Contract
{
   

    
        public interface IOrderService
        {
            // GET
            Task<OrderDto?> GetOrderByIdAsync(int id);
            Task<IEnumerable<OrderDto>> GetAllOrdersAsync();

            // POST
            Task<OrderDto> PostOrderAsync(CreateOrderDto createOrderDto);

            // PUT
            Task<OrderDto?> PutOrderAsync(int id, UpdateOrderDto updateOrderDto);

            // DELETE
            Task<bool> DeleteOrderAsync(int id);
        }
    
}
