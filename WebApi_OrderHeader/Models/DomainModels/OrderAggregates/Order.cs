using System.ComponentModel.DataAnnotations.Schema;
namespace WebApi_OrderHeader.Models.DomainModels.OrderAggregates
{
        public class Order
        {
            public int Id { get; set; }
            public Guid GuidKey { get; set; }
            public DateTime OrderDate { get; set; }
            public string CustomerName { get; set; }
           // public decimal TotalAmount { get; set; }
            public ICollection<OrderItem> OrderItems { get; set; } //= new List<OrderItem>();
        }
    
}
