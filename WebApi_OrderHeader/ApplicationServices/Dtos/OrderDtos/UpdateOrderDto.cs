namespace WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos
{
    
        public class UpdateOrderDto
        {
            public string CustomerName { get; set; }
            public DateTime OrderDate { get; set; }
            public List<UpdateOrderItemDto> OrderItems { get; set; } = new List<UpdateOrderItemDto>();
        }

        public class UpdateOrderItemDto
        {
            public int Id { get; set; }
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }
    
}
