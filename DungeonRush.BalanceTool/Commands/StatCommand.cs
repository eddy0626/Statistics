using CommandLine;
using Spectre.Console;
using DungeonRush.BalanceTool.Services;

namespace DungeonRush.BalanceTool.Commands;

[Verb("stat", HelpText = "스탯 정보 조회")]
public class StatOptions
{
    [Value(0, MetaName = "id", Required = false, HelpText = "스탯 ID (없으면 전체 목록)")]
    public string? StatId { get; set; }

    [Option("category", Required = false, HelpText = "카테고리로 필터링")]
    public string? Category { get; set; }

    [Option("csv", Required = false, HelpText = "CSV 파일 경로", Default = "Data/stats.csv")]
    public string CsvPath { get; set; } = "Data/stats.csv";
}

public static class StatCommand
{
    public static int Execute(StatOptions options)
    {
        try
        {
            var csvPath = Path.IsPathRooted(options.CsvPath)
                ? options.CsvPath
                : Path.Combine(AppContext.BaseDirectory, options.CsvPath);

            if (!File.Exists(csvPath))
            {
                csvPath = Path.Combine(Directory.GetCurrentDirectory(), options.CsvPath);
            }

            var statService = new StatService(csvPath);

            if (!string.IsNullOrEmpty(options.StatId))
            {
                return ShowSingleStat(statService, options.StatId);
            }

            if (!string.IsNullOrEmpty(options.Category))
            {
                return ShowStatsByCategory(statService, options.Category);
            }

            return ShowAllStats(statService);
        }
        catch (FileNotFoundException ex)
        {
            AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
            return 1;
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]오류: {ex.Message}[/]");
            return 1;
        }
    }

    private static int ShowSingleStat(StatService statService, string statId)
    {
        var stat = statService.GetStatById(statId);

        if (stat == null)
        {
            AnsiConsole.MarkupLine($"[red]스탯 '{statId}'을(를) 찾을 수 없습니다.[/]");
            return 1;
        }

        var panel = new Panel(
            new Rows(
                new Markup($"[bold]ID:[/] {stat.Id}"),
                new Markup($"[bold]카테고리:[/] {stat.Category}"),
                new Markup($"[bold]스탯명:[/] {stat.StatName}"),
                new Markup($"[bold]설명:[/] {stat.Description}"),
                new Markup($"[bold]기본값:[/] {stat.BaseValue}"),
                new Markup($"[bold]성장률:[/] {stat.GrowthRate}")
            )
        );

        panel.Header = new PanelHeader($"[bold yellow] {stat.StatName} [/]");
        panel.Border = BoxBorder.Rounded;
        panel.Padding = new Padding(2, 1);

        AnsiConsole.Write(panel);

        // 레벨별 미리보기
        AnsiConsole.WriteLine();
        var previewTable = new Table();
        previewTable.Border = TableBorder.Rounded;
        previewTable.Title = new TableTitle("[bold]레벨별 값 미리보기[/]");

        previewTable.AddColumn("레벨");
        previewTable.AddColumn("값");
        previewTable.AddColumn("비용 (base=10)");

        for (int level = 0; level <= 10; level += 2)
        {
            var value = BalanceCalculator.CalculateStatAtLevel(stat.BaseValue, stat.GrowthRate, level);
            var cost = BalanceCalculator.CalculateNextCost(10, stat.GrowthRate, level);
            previewTable.AddRow(level.ToString(), value.ToString("N2"), cost.ToString("N2"));
        }

        AnsiConsole.Write(previewTable);

        return 0;
    }

    private static int ShowStatsByCategory(StatService statService, string category)
    {
        var stats = statService.GetStatsByCategory(category).ToList();

        if (!stats.Any())
        {
            AnsiConsole.MarkupLine($"[yellow]카테고리 '{category}'에 해당하는 스탯이 없습니다.[/]");
            return 1;
        }

        var table = CreateStatsTable($"카테고리: {category}");

        foreach (var stat in stats)
        {
            table.AddRow(
                stat.Id,
                stat.Category,
                stat.StatName,
                stat.Description,
                stat.BaseValue.ToString("N2"),
                stat.GrowthRate.ToString("N4")
            );
        }

        AnsiConsole.Write(table);
        return 0;
    }

    private static int ShowAllStats(StatService statService)
    {
        var stats = statService.GetAllStats().ToList();

        if (!stats.Any())
        {
            AnsiConsole.MarkupLine("[yellow]등록된 스탯이 없습니다.[/]");
            return 1;
        }

        var table = CreateStatsTable("전체 스탯 목록");

        foreach (var stat in stats)
        {
            var categoryColor = stat.Category switch
            {
                "생존" => "green",
                "공격" => "red",
                "스킬/시전" => "blue",
                "유틸리티" => "yellow",
                _ => "white"
            };

            table.AddRow(
                $"[bold]{stat.Id}[/]",
                $"[{categoryColor}]{stat.Category}[/]",
                stat.StatName,
                stat.Description,
                stat.BaseValue.ToString("N2"),
                stat.GrowthRate.ToString("N4")
            );
        }

        AnsiConsole.Write(table);
        return 0;
    }

    private static Table CreateStatsTable(string title)
    {
        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle($"[bold yellow]{title}[/]");

        table.AddColumn(new TableColumn("[bold]ID[/]").Centered());
        table.AddColumn(new TableColumn("[bold]카테고리[/]").Centered());
        table.AddColumn(new TableColumn("[bold]스탯명[/]"));
        table.AddColumn(new TableColumn("[bold]설명[/]"));
        table.AddColumn(new TableColumn("[bold]기본값[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]성장률[/]").RightAligned());

        return table;
    }
}
