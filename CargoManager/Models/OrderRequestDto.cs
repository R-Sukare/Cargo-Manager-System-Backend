namespace CargoManager.Models
{
    public class OrderRequestDto
    {
        public int EmployeeId { get; set; }
        public int CustomerId { get; set; }
        public int CargoTypeId { get; set; }
        public int DestinationCityId { get; set; }
        public decimal TotalPrice { get; set; }
        public List<Product> Products { get; set; }
    }
}
