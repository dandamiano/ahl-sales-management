namespace AHL.Sales.Api.DTOs
{
    public class CreateSaleDto
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
