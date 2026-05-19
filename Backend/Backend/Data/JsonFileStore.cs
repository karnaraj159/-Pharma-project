using System.Text.Json;
using Backend.Models;

namespace Backend.Data;

public class JsonFileStore
{
    private readonly string _dataDir;

    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    public JsonFileStore(string dataDir)
    {
        _dataDir = dataDir;
        Directory.CreateDirectory(_dataDir);

        EnsureFile("medicines.json");
        EnsureFile("sales.json");
    }

    private void EnsureFile(string fileName)
    {
        var path = Path.Combine(_dataDir, fileName);
        if (File.Exists(path)) return;
        File.WriteAllText(path, "[]");
    }

    public async Task<List<Medicine>> ReadMedicinesAsync(CancellationToken ct)
    {
        var path = Path.Combine(_dataDir, "medicines.json");
        var json = await File.ReadAllTextAsync(path, ct);
        return JsonSerializer.Deserialize<List<Medicine>>(json, _options) ?? new List<Medicine>();
    }

    public async Task WriteMedicinesAsync(List<Medicine> medicines, CancellationToken ct)
    {
        var path = Path.Combine(_dataDir, "medicines.json");
        var json = JsonSerializer.Serialize(medicines, _options);
        await File.WriteAllTextAsync(path, json, ct);
    }

    public async Task<List<SaleRecord>> ReadSalesAsync(CancellationToken ct)
    {
        var path = Path.Combine(_dataDir, "sales.json");
        var json = await File.ReadAllTextAsync(path, ct);
        return JsonSerializer.Deserialize<List<SaleRecord>>(json, _options) ?? new List<SaleRecord>();
    }

    public async Task WriteSalesAsync(List<SaleRecord> sales, CancellationToken ct)
    {
        var path = Path.Combine(_dataDir, "sales.json");
        var json = JsonSerializer.Serialize(sales, _options);
        await File.WriteAllTextAsync(path, json, ct);
    }
}

