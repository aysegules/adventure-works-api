namespace AdventureWorksAPI.DTOs.Product
{
    public class ProductResponseDto
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = null!;

        public string ProductNumber { get; set; } = null!;

        public bool MakeFlag { get; set; }

        public bool FinishedGoodsFlag { get; set; }

        public string? Color { get; set; }

        public decimal StandardCost { get; set; }

        public decimal ListPrice { get; set; }

        public string? Size { get; set; }

        public decimal? Weight { get; set; }

        public int DaysToManufacture { get; set; }

        public int? ProductSubcategoryId { get; set; }

        public int? ProductModelId { get; set; }

        public DateTime SellStartDate { get; set; }

        public DateTime? SellEndDate { get; set; }

        public DateTime? DiscontinuedDate { get; set; }
    }
}
