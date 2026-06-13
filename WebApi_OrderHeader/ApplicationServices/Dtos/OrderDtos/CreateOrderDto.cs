namespace WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos
{
   
        public class CreateOrderDto
        {
            public string CustomerName { get; set; }
            public DateTime OrderDate { get; set; }
            public List<CreateOrderItemDto> OrderItems { get; set; } = new List<CreateOrderItemDto>();
        }

        public class CreateOrderItemDto
        {
            public string ProductName { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }
   
}
