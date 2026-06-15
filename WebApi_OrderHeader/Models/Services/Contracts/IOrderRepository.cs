using WebApi_OrderHeader.Models.DomainModels.OrderAggregates;

namespace WebApi_OrderHeader.Models.Services.Contracts
{



    public interface IOrderRepository
    {
        // GET
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetAllAsync();

        // POST (ایجاد)
        Task<Order> PostAsync(Order order);

        // PUT 
        Task<Order?> PutAsync(int id, Order order);
        // PUT2 
        Task<Order?> PutAsync(Order order);
        // DELETE
        Task<bool> DeleteAsync(Order order);

        // DELETE2
        Task<bool> DeleteAsync(int id);

        // ذخیره تغییرات
        Task<int> SaveChangesAsync();
    }

}
