using Backend.Data;
using Backend.Models;

namespace Backend.Services;

public class MedicineService
{
    private readonly JsonFileStore _store;

    public MedicineService(JsonFileStore store)
    {
        _store = store;
    }

    public async Task<List<Medicine>> GetAllAsync(CancellationToken ct)
    {
        return await _store.ReadMedicinesAsync(ct);
    }

    public async Task<Medicine> AddAsync(CreateMedicineRequest request, CancellationToken ct)
    {
        var medicines = await _store.ReadMedicinesAsync(ct);

        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Brand = request.Brand.Trim(),
            Notes = request.Notes.Trim(),
            ExpiryDate = request.ExpiryDate.Date,
            Quantity = request.Quantity,
            Price = request.Price
        };

        medicines.Add(medicine);
        await _store.WriteMedicinesAsync(medicines, ct);

        return medicine;
    }

    public async Task<List<Medicine>> SearchByNameAsync(string name, CancellationToken ct)
    {
        var medicines = await _store.ReadMedicinesAsync(ct);
        if (string.IsNullOrWhiteSpace(name)) return medicines;

        var q = name.Trim().ToLowerInvariant();
        return medicines
            .Where(m => (m.FullName ?? string.Empty).ToLowerInvariant().Contains(q))
            .ToList();
    }
}

