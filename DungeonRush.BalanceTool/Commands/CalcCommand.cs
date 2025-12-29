using CommandLine;
using Spectre.Console;
using DungeonRush.BalanceTool.Services;

namespace DungeonRush.BalanceTool.Commands;

[Verb("calc", HelpText = "게임 밸런스 계산 명령어")]
public class CalcOptions
{
    [Value(0, MetaName = "type", Required = true, HelpText = "계산 유형: cost, bulk, max-buy, production, dps, luck")]
    public string Type { get; set; } = string.Empty;

    [Option("stat", Required = false, HelpText = "스탯 ID")]
    public string? StatId { get; set; }

    [Option("base", Required = false, HelpText = "기본 가격/값")]
    public double Base { get; set; }

    [Option("rate", Required = false, HelpText = "성장률")]
    public double Rate { get; set; } = 1.0;

    [Option("owned", Required = false, HelpText = "보유 수량")]
    public int Owned { get; set; }

    [Option("count", Required = false, HelpText = "구매할 수량")]
    public int Count { get; set; } = 1;

    [Option("currency", Required = false, HelpText = "보유 재화")]
    public double Currency { get; set; }

    [Option("multiplier", Required = false, HelpText = "배율", Default = 1.0)]
    public double Multiplier { get; set; } = 1.0;

    [Option("base-dmg", Required = false, HelpText = "기본 데미지")]
    public double BaseDamage { get; set; }

    [Option("crit-rate", Required = false, HelpText = "치명타 확률 (%)")]
    public double CritRate { get; set; }

    [Option("crit-dmg", Required = false, HelpText = "치명타 피해 배율 (%)")]
    public double CritDamage { get; set; } = 150;

    [Option("luk", Required = false, HelpText = "행운 수치")]
    public double Luck { get; set; }
}

public static class CalcCommand
{
    public static int Execute(CalcOptions options)
    {
        try
        {
            return options.Type.ToLower() switch
            {
                "cost" => ExecuteCost(options),
                "bulk" => ExecuteBulk(options),
                "max-buy" => ExecuteMaxBuy(options),
                "production" => ExecuteProduction(options),
                "dps" => ExecuteDps(options),
                "luck" => ExecuteLuck(options),
                _ => ShowHelp()
            };
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]오류: {ex.Message}[/]");
            return 1;
        }
    }

    private static int ExecuteCost(CalcOptions options)
    {
        var result = BalanceCalculator.CalculateNextCost(options.Base, options.Rate, options.Owned);

        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]다음 구매 비용[/]");

        table.AddColumn("항목");
        table.AddColumn("값");

        table.AddRow("기본 가격", options.Base.ToString("N2"));
        table.AddRow("성장률", options.Rate.ToString("N4"));
        table.AddRow("현재 보유", options.Owned.ToString());
        table.AddRow("[bold green]다음 비용[/]", $"[bold green]{result:N2}[/]");

        AnsiConsole.Write(table);
        return 0;
    }

    private static int ExecuteBulk(CalcOptions options)
    {
        var result = BalanceCalculator.CalculateBulkCost(options.Base, options.Rate, options.Owned, options.Count);

        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]대량 구매 비용[/]");

        table.AddColumn("항목");
        table.AddColumn("값");

        table.AddRow("기본 가격", options.Base.ToString("N2"));
        table.AddRow("성장률", options.Rate.ToString("N4"));
        table.AddRow("현재 보유", options.Owned.ToString());
        table.AddRow("구매 수량", options.Count.ToString());
        table.AddRow("[bold green]총 비용[/]", $"[bold green]{result:N2}[/]");

        AnsiConsole.Write(table);
        return 0;
    }

    private static int ExecuteMaxBuy(CalcOptions options)
    {
        var result = BalanceCalculator.CalculateMaxBuy(options.Base, options.Rate, options.Owned, options.Currency);
        var totalCost = BalanceCalculator.CalculateBulkCost(options.Base, options.Rate, options.Owned, result);

        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]최대 구매 가능 수량[/]");

        table.AddColumn("항목");
        table.AddColumn("값");

        table.AddRow("기본 가격", options.Base.ToString("N2"));
        table.AddRow("성장률", options.Rate.ToString("N4"));
        table.AddRow("현재 보유", options.Owned.ToString());
        table.AddRow("보유 재화", options.Currency.ToString("N2"));
        table.AddRow("[bold green]최대 구매 가능[/]", $"[bold green]{result}개[/]");
        table.AddRow("예상 비용", totalCost.ToString("N2"));
        table.AddRow("잔여 재화", (options.Currency - totalCost).ToString("N2"));

        AnsiConsole.Write(table);
        return 0;
    }

    private static int ExecuteProduction(CalcOptions options)
    {
        var result = BalanceCalculator.CalculateProduction(options.Base, options.Owned, options.Multiplier);

        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]총 생산량[/]");

        table.AddColumn("항목");
        table.AddColumn("값");

        table.AddRow("기본 생산", options.Base.ToString("N2"));
        table.AddRow("보유 수량", options.Owned.ToString());
        table.AddRow("배율", options.Multiplier.ToString("N2"));
        table.AddRow("[bold green]총 생산량[/]", $"[bold green]{result:N2}[/]");

        AnsiConsole.Write(table);
        return 0;
    }

    private static int ExecuteDps(CalcOptions options)
    {
        var result = BalanceCalculator.CalculateExpectedDps(options.BaseDamage, options.CritRate, options.CritDamage);

        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]기대 DPS[/]");

        table.AddColumn("항목");
        table.AddColumn("값");

        table.AddRow("기본 데미지", options.BaseDamage.ToString("N2"));
        table.AddRow("치명타 확률", $"{options.CritRate:N2}%");
        table.AddRow("치명타 배율", $"{options.CritDamage:N2}%");
        table.AddRow("[bold green]기대 DPS[/]", $"[bold green]{result:N2}[/]");

        // 추가 분석
        var dpsIncrease = (result / options.BaseDamage - 1) * 100;
        table.AddRow("DPS 증가율", $"+{dpsIncrease:N2}%");

        AnsiConsole.Write(table);
        return 0;
    }

    private static int ExecuteLuck(CalcOptions options)
    {
        var rareWeight = BalanceCalculator.CalculateRareWeight(options.Luck);
        var legendaryWeight = BalanceCalculator.CalculateLegendaryWeight(options.Luck);
        var (common, rare, legendary) = BalanceCalculator.CalculateDropRates(options.Luck);

        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]행운 효과[/]");

        table.AddColumn("등급");
        table.AddColumn("가중치");
        table.AddColumn("확률");

        table.AddRow("일반", "90.00", $"[dim]{common:N2}%[/]");
        table.AddRow("[blue]희귀[/]", $"[blue]{rareWeight:N2}[/]", $"[blue]{rare:N2}%[/]");
        table.AddRow("[yellow]전설[/]", $"[yellow]{legendaryWeight:N2}[/]", $"[yellow]{legendary:N2}%[/]");

        AnsiConsole.Write(table);

        // 비교 테이블 (행운 0일 때와 비교)
        if (options.Luck > 0)
        {
            var (commonBase, rareBase, legendaryBase) = BalanceCalculator.CalculateDropRates(0);

            AnsiConsole.WriteLine();
            var compareTable = new Table();
            compareTable.Border = TableBorder.Rounded;
            compareTable.Title = new TableTitle("[bold]행운 0 대비 변화[/]");

            compareTable.AddColumn("등급");
            compareTable.AddColumn("기본 확률");
            compareTable.AddColumn("현재 확률");
            compareTable.AddColumn("변화");

            compareTable.AddRow("희귀", $"{rareBase:N2}%", $"{rare:N2}%", $"[green]+{rare - rareBase:N2}%[/]");
            compareTable.AddRow("전설", $"{legendaryBase:N2}%", $"{legendary:N2}%", $"[green]+{legendary - legendaryBase:N2}%[/]");

            AnsiConsole.Write(compareTable);
        }

        return 0;
    }

    private static int ShowHelp()
    {
        AnsiConsole.MarkupLine("[bold yellow]사용 가능한 계산 유형:[/]");
        AnsiConsole.MarkupLine("  [green]cost[/]       - 다음 구매 비용");
        AnsiConsole.MarkupLine("  [green]bulk[/]       - 대량 구매 비용");
        AnsiConsole.MarkupLine("  [green]max-buy[/]    - 최대 구매 가능 수량");
        AnsiConsole.MarkupLine("  [green]production[/] - 생산량 계산");
        AnsiConsole.MarkupLine("  [green]dps[/]        - 기대 DPS");
        AnsiConsole.MarkupLine("  [green]luck[/]       - 행운 효과");
        return 1;
    }
}
