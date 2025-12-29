using CommandLine;
using Spectre.Console;
using DungeonRush.BalanceTool.Commands;

namespace DungeonRush.BalanceTool;

class Program
{
    static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // 인자가 없으면 도움말 표시
        if (args.Length == 0)
        {
            ShowBanner();
            ShowHelp();
            return 0;
        }

        return Parser.Default.ParseArguments<CalcOptions, StatOptions, SimOptions>(args)
            .MapResult(
                (CalcOptions opts) => CalcCommand.Execute(opts),
                (StatOptions opts) => StatCommand.Execute(opts),
                (SimOptions opts) => SimCommand.Execute(opts),
                errs => HandleParseError(errs)
            );
    }

    static void ShowBanner()
    {
        AnsiConsole.Write(
            new FigletText("DungeonRush")
                .LeftJustified()
                .Color(Color.Yellow));

        AnsiConsole.MarkupLine("[bold]Game Balance Tool[/] v1.0.0");
        AnsiConsole.WriteLine();
    }

    static void ShowHelp()
    {
        var table = new Table();
        table.Border = TableBorder.Rounded;
        table.Title = new TableTitle("[bold yellow]사용 가능한 명령어[/]");

        table.AddColumn("[bold]명령어[/]");
        table.AddColumn("[bold]설명[/]");
        table.AddColumn("[bold]예시[/]");

        table.AddRow(
            "[green]calc cost[/]",
            "다음 구매 비용 계산",
            "calc cost --base 10 --rate 1.08 --owned 5"
        );

        table.AddRow(
            "[green]calc bulk[/]",
            "대량 구매 비용 계산",
            "calc bulk --base 10 --rate 1.08 --owned 5 --count 10"
        );

        table.AddRow(
            "[green]calc max-buy[/]",
            "최대 구매 가능 수량",
            "calc max-buy --base 10 --rate 1.08 --owned 5 --currency 1000"
        );

        table.AddRow(
            "[green]calc production[/]",
            "총 생산량 계산",
            "calc production --base 5 --owned 10 --multiplier 1.5"
        );

        table.AddRow(
            "[green]calc dps[/]",
            "기대 DPS 계산",
            "calc dps --base-dmg 100 --crit-rate 25 --crit-dmg 200"
        );

        table.AddRow(
            "[green]calc luck[/]",
            "행운 효과 계산",
            "calc luck --luk 50"
        );

        table.AddRow(
            "[blue]stat[/]",
            "전체 스탯 목록",
            "stat"
        );

        table.AddRow(
            "[blue]stat <ID>[/]",
            "특정 스탯 조회",
            "stat S01"
        );

        table.AddRow(
            "[magenta]sim level[/]",
            "레벨별 성장 시뮬레이션",
            "sim level --stat S01 --from 0 --to 50"
        );

        AnsiConsole.Write(table);

        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[dim]각 명령어에 --help 옵션을 붙이면 상세 도움말을 볼 수 있습니다.[/]");
    }

    static int HandleParseError(IEnumerable<Error> errors)
    {
        var errorList = errors.ToList();

        if (errorList.Any(e => e is HelpRequestedError or VersionRequestedError))
        {
            return 0;
        }

        return 1;
    }
}
