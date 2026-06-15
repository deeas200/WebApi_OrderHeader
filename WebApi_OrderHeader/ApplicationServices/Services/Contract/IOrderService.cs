
using WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos;
namespace WebApi_OrderHeader.ApplicationServices.Services.Contract
{



    public interface IOrderService
    {
        // GET

        Task<IEnumerable<OrderDto>> GetAllOrderAsync();
        Task<OrderDto?> GetOrderByIdAsync(int id);


        // POST
        Task<OrderDto> PostOrderAsync(CreateOrderDto createOrderDto);

        // PUT
        Task<OrderDto?> PutOrderAsync(int id, UpdateOrderDto updateOrderDto);
        // PUT
        Task<OrderDto?> PutOrderAsync(UpdateOrderDto updateOrderDto);

        // DELETE
        Task<bool> DeleteOrderAsync(int id);
        // DELETE
        Task<bool> DeleteOrderAsync(DeleteOrderDto deleteOrderDto);
    }

}
