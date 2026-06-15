namespace WebApi_OrderHeader.ApplicationServices.Dtos.OrderDtos
{
    public class DeleteOrderDto
    {
        public int Id { get; set; }
        public Guid GuidKey { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
       // public decimal TotalAmount { get; set; }
    }
}
