using Microsoft.EntityFrameworkCore;
using WebApi_OrderHeader.Models.DBContext;
using WebApi_OrderHeader.Models.DomainModels.OrderAggregates;
using WebApi_OrderHeader.Models.Services.Contracts;
namespace WebApi_OrderHeader.Models.Services.Repositories
{
        public class OrderRepository : IOrderRepository
        {
            private readonly AppDbContext _context;

            public OrderRepository(AppDbContext context)
            {
                _context = context;
            }

            // GET: دریافت سفارش با شناسه
            public async Task<Order?> GetByIdAsync(int id)
            {
                return await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.Id == id);
            }

            // GET: دریافت همه سفارش‌ها
            public async Task<IEnumerable<Order>> GetAllAsync()
            {
                return await _context.Orders
                    .Include(o => o.OrderItems)
                    .ToListAsync();
            }

            // POST: ایجاد سفارش جدید
            public async Task<Order> PostAsync(Order order)
            {
                // تنظیم GuidKey اگر خالی است
                if (order.GuidKey == Guid.Empty)
                    order.GuidKey = Guid.NewGuid();

                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();
                return order;
            }

            // PUT: ویرایش کامل سفارش
            public async Task<Order?> PutAsync(int id, Order order)
            {
                var existingOrder = await GetByIdAsync(id);
                if (existingOrder == null)
                    return null;

                // بروزرسانی فیلدها
                existingOrder.OrderDate = order.OrderDate;
                existingOrder.CustomerName = order.CustomerName;
                existingOrder.TotalAmount = order.TotalAmount;

                // بروزرسانی آیتم‌های سفارش (اختیاری: حذف و اضافه مجدد)
                if (order.OrderItems != null && order.OrderItems.Any())
                {
                    _context.OrderItems.RemoveRange(existingOrder.OrderItems);
                    existingOrder.OrderItems = order.OrderItems;
                }

                await _context.SaveChangesAsync();
                return existingOrder;
            }

            // DELETE: حذف سفارش
            public async Task<bool> DeleteAsync(int id)
            {
                var order = await GetByIdAsync(id);
                if (order == null)
                    return false;

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                return true;
            }

            // ذخیره تغییرات (در صورت نیاز در متدهای دیگر)
            public async Task<int> SaveChangesAsync()
            {
                return await _context.SaveChangesAsync();
            }
        }
    
}
