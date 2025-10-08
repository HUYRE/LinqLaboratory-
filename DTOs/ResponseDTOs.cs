namespace LinqLaboratory.DTOs
{
    public class ClientDTO
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }

    public class ProductDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
    }

    public class OrderProductDTO
    {
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
    }

    public class OrderTotalQuantityDTO
    {
        public int OrderId { get; set; }
        public int TotalQuantity { get; set; }
    }

    public class AveragePriceDTO
    {
        public decimal AveragePrice { get; set; }
    }

    public class OrderInfoDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string ClientName { get; set; } = null!;
    }

    public class ClientOrderCountDTO
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = null!;
        public int OrderCount { get; set; }
    }

    public class OrderDetailDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string ClientName { get; set; } = null!;
        public List<OrderProductDTO> Products { get; set; } = new();
    }
}