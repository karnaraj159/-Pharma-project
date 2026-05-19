namespace Backend.Models;

public class SaleRecord
{
    public Guid Id { get; set; }
    public Guid MedicineId { get; set; }
    public int QuantitySold { get; set; }
    public DateTime SoldAt { get; set; }
}

