using CommandLine;
using Spectre.Console;
using DungeonRush.BalanceTool.Services;

namespace DungeonRush.BalanceTool.Commands;

[Verb("sim", HelpText = "시뮬레이션 명령어")]
public class SimOptions
{
    [Value(0, MetaName = "type", Required = true, HelpText = "시뮬레이션 유형: level")]
    public string Type { get; set; } = string.Empty;

    [Option("from", Required = false, HelpText = "시작 레벨", Default = 0)]
    public int FromLevel { get; set; } = 0;

    [Option("to", Required = false, HelpText = "끝 레벨", Default = 20)]
    public int ToLevel { get; set; } = 20;

    [Option("stat", Required = false, HelpText = "스탯 ID")]
    public string? StatId { get; set; }

    [Option("base", Required = false, HelpText = "기본값 (스탯 없이 사용시)")]
    public double BaseValue { get; set; } = 100;

    [Option("rate", Required = false, HelpText = "성장률 (스탯 없이 사용시)")]
    public double GrowthRate { get; set; } = 1.1;

    [Option("cost-base", Required = false, HelpText = "기본 비용", Default = 10.0)]
    public double CostBase { get; set; } = 10;

    [Option("csv", Required = false, HelpText = "CSV 파일 경로", Default = "Data/stats.csv")]
    public string CsvPath { get; set; } = "Data/stats.csv";

    [Option("step", Required = false, HelpText = "레벨 단계", Default = 1)]
    public int Step { get; set; } = 1;
}

public static class SimCommand
{
    public static int Execute(SimOptions options)
    {
        try
        {
            return options.Type.ToLower() switch
            {
                "level" => ExecuteLevelSimulation(options),
                _ => ShowHelp()
            };
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]오류: {ex.Message}[/]");
            return 1;
        }
    }

    private static int ExecuteLevelSimulation(SimOptions options)
    {
        double baseValue = options.BaseValue;
        double growthRate = options.GrowthRate;
        string statName = "커스텀";

        // 스탯 ID가 제공되면 CSV에서 로드
        if (!string.IsNullOrEmpty(options.StatId))
        {
            var csvPath = Path.IsPathRooted(options.CsvPath)
                ? options.CsvPath
                : Path.Combine(AppContext.BaseDirectory, options.CsvPath);

            if (!File.Exists(csvPath))
            {
                csvPath = Path.Combine(Directory.GetCurrentDirectory(), options.CsvPath);
            }

            var statService = new StatService(csvPath);
            var stat = statService.GetStatById(options.StatId);

            if (stat == null)
            {
                AnsiConsole.MarkupLine($"[red]스탯 '{options.StatId}'을(를) 찾을 수 없습니다.[/]");
                return 1;
            }

            baseValue = stat.BaseValue;
            growthRate = stat.GrowthRate;
            statName = stat.StatName;
        }

        // 테이블 생성
        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle($"[bold yellow]{statName} 레벨 시뮬레이션 (Lv.{options.FromLevel} → Lv.{options.ToLevel})[/]");

        table.AddColumn(new TableColumn("[bold]레벨[/]").Centered());
        table.AddColumn(new TableColumn("[bold]스탯 값[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]다음 비용[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]누적 비용[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]이전 대비[/]").RightAligned());

        double previousValue = 0;
        double cumulativeCost = 0;

        for (int level = options.FromLevel; level <= options.ToLevel; level += options.Step)
        {
            var value = BalanceCalculator.CalculateStatAtLevel(baseValue, growthRate, level);
            var nextCost = BalanceCalculator.CalculateNextCost(options.CostBase, growthRate, level);

            // 누적 비용 계산 (FromLevel부터 현재 레벨까지)
            if (level > options.FromLevel)
            {
                cumulativeCost += BalanceCalculator.CalculateBulkCost(
                    options.CostBase, growthRate, level - options.Step, options.Step);
            }

            var increase = level > options.FromLevel && previousValue > 0
                ? $"[green]+{((value / previousValue - 1) * 100):N1}%[/]"
                : "-";

            var levelColor = level % 10 == 0 ? "yellow" : "white";

            table.AddRow(
                $"[{levelColor}]{level}[/]",
                value.ToString("N2"),
                nextCost.ToString("N2"),
                cumulativeCost.ToString("N2"),
                increase
            );

            previousValue = value;
        }

        AnsiConsole.Write(table);

        // 요약 정보
        AnsiConsole.WriteLine();
        var summaryPanel = new Panel(
            new Rows(
                new Markup($"[bold]기본값:[/] {baseValue:N2}"),
                new Markup($"[bold]성장률:[/] {growthRate:N4} ({(growthRate - 1) * 100:N2}% 증가/레벨)"),
                new Markup($"[bold]총 성장:[/] {BalanceCalculator.CalculateStatAtLevel(baseValue, growthRate, options.ToLevel) / BalanceCalculator.CalculateStatAtLevel(baseValue, growthRate, options.FromLevel):N2}배"),
                new Markup($"[bold]총 비용:[/] {cumulativeCost:N2}")
            )
        );
        summaryPanel.Header = new PanelHeader("[bold] 요약 [/]");
        summaryPanel.Border = BoxBorder.Rounded;

        AnsiConsole.Write(summaryPanel);

        return 0;
    }

    private static int ShowHelp()
    {
        AnsiConsole.MarkupLine("[bold yellow]사용 가능한 시뮬레이션 유형:[/]");
        AnsiConsole.MarkupLine("  [green]level[/] - 레벨 구간별 스탯 성장 시뮬레이션");
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[bold]예시:[/]");
        AnsiConsole.MarkupLine("  sim level --stat S01 --from 0 --to 50");
        AnsiConsole.MarkupLine("  sim level --base 100 --rate 1.08 --from 0 --to 30");
        return 1;
    }
}
