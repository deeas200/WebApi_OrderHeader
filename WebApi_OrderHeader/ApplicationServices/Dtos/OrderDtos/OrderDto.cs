namespace WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos
{
    
        public class OrderDto
        {
            public int Id { get; set; }
            public Guid GuidKey { get; set; }
            public DateTime OrderDate { get; set; }
            public string CustomerName { get; set; }
            public decimal TotalAmount { get; set; }
            public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
        }

        public class OrderItemDto
        {
            public int Id { get; set; }
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal TotalPrice { get; set; }
        }
    
}
