using Backend.Data;
using Backend.Models;

namespace Backend.Services;

public class SalesService
{
    private readonly JsonFileStore _store;

    public SalesService(JsonFileStore store)
    {
        _store = store;
    }

    public async Task<List<SaleRecord>> GetAllAsync(CancellationToken ct)
    {
        return await _store.ReadSalesAsync(ct);
    }

    public async Task<SaleRecord> SellAsync(SellMedicineRequest request, CancellationToken ct)
    {
        var medicines = await _store.ReadMedicinesAsync(ct);
        var sales = await _store.ReadSalesAsync(ct);

        var medicine = medicines.FirstOrDefault(m => m.Id == request.MedicineId);
        if (medicine is null)
            throw new InvalidOperationException("Medicine not found");

        if (request.QuantitySold > medicine.Quantity)
            throw new InvalidOperationException("Not enough quantity in stock");

        medicine.Quantity -= request.QuantitySold;

        var sale = new SaleRecord
        {
            Id = Guid.NewGuid(),
            MedicineId = medicine.Id,
            QuantitySold = request.QuantitySold,
            SoldAt = DateTime.UtcNow
        };

        sales.Add(sale);

        await _store.WriteMedicinesAsync(medicines, ct);
        await _store.WriteSalesAsync(sales, ct);

        return sale;
    }
}

