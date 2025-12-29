using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using DungeonRush.BalanceTool.Models;

namespace DungeonRush.BalanceTool.Services;

public class StatService
{
    private readonly List<StatData> _stats;

    public StatService(string csvPath)
    {
        _stats = LoadStats(csvPath);
    }

    private static List<StatData> LoadStats(string csvPath)
    {
        if (!File.Exists(csvPath))
        {
            throw new FileNotFoundException($"CSV 파일을 찾을 수 없습니다: {csvPath}");
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            HeaderValidated = null
        };

        using var reader = new StreamReader(csvPath);
        using var csv = new CsvReader(reader, config);
        return csv.GetRecords<StatData>().ToList();
    }

    public StatData? GetStatById(string id)
    {
        return _stats.FirstOrDefault(s =>
            s.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<StatData> GetStatsByCategory(string category)
    {
        return _stats.Where(s =>
            s.Category.Contains(category, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<StatData> GetAllStats()
    {
        return _stats;
    }

    public bool StatExists(string id)
    {
        return _stats.Any(s => s.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }
}
