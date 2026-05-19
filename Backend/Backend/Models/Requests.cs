using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class CreateMedicineRequest
{
    [Required]
    [StringLength(200)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(100)]
    public string Brand { get; set; } = string.Empty;

    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;

    [Required]
    public DateTime ExpiryDate { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
}

public class SellMedicineRequest
{
    [Required]
    public Guid MedicineId { get; set; }

    [Range(1, int.MaxValue)]
    public int QuantitySold { get; set; }
}

