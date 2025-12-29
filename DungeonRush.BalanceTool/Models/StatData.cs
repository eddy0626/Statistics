using CsvHelper.Configuration.Attributes;

namespace DungeonRush.BalanceTool.Models;

public class StatData
{
    [Name("ID")]
    public string Id { get; set; } = string.Empty;

    [Name("카테고리")]
    public string Category { get; set; } = string.Empty;

    [Name("스탯명")]
    public string StatName { get; set; } = string.Empty;

    [Name("설명")]
    public string Description { get; set; } = string.Empty;

    [Name("기본값")]
    public double BaseValue { get; set; }

    [Name("성장률")]
    public double GrowthRate { get; set; }
}
