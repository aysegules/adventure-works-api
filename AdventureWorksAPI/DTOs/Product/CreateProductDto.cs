using System.ComponentModel.DataAnnotations;

namespace AdventureWorksAPI.DTOs.Product
{
    public class CreateProductDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(25)]
        public string ProductNumber { get; set; } = null!;

        public bool MakeFlag { get; set; } = true;

        public bool FinishedGoodsFlag { get; set; } = true;

        [StringLength(15)]
        public string? Color { get; set; }

        [Range(0, short.MaxValue)]
        public short SafetyStockLevel { get; set; }

        [Range(0, short.MaxValue)]
        public short ReorderPoint { get; set; }

        [Range(typeof(decimal), "0", "999999.99")]
        public decimal StandardCost { get; set; }

        [Range(typeof(decimal), "0", "999999.99")]
        public decimal ListPrice { get; set; }

        [StringLength(5)]
        public string? Size { get; set; }

        [StringLength(3)]
        public string? SizeUnitMeasureCode { get; set; }

        [StringLength(3)]
        public string? WeightUnitMeasureCode { get; set; }

        [Range(typeof(decimal), "0", "999999.99")]
        public decimal? Weight { get; set; }

        [Range(0, int.MaxValue)]
        public int DaysToManufacture { get; set; }

        [StringLength(2)]
        public string? ProductLine { get; set; }

        [StringLength(2)]
        public string? Class { get; set; }

        [StringLength(2)]
        public string? Style { get; set; }

        public int? ProductSubcategoryId { get; set; }

        public int? ProductModelId { get; set; }

        public DateTime SellStartDate { get; set; }

        public DateTime? SellEndDate { get; set; }

        public DateTime? DiscontinuedDate { get; set; }
    }
}
