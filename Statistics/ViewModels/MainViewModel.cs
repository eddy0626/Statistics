using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DungeonRush.BalanceTool.Models;
using DungeonRush.BalanceTool.Services;

namespace Statistics.ViewModels;

public partial class MainViewModel : ObservableObject
{
    #region 스탯 데이터

    [ObservableProperty]
    private ObservableCollection<StatData> _stats = new();

    [ObservableProperty]
    private StatData? _selectedStat;

    #endregion

    #region 비용 계산 탭

    [ObservableProperty] private double _costBase = 10;
    [ObservableProperty] private double _costRate = 1.08;
    [ObservableProperty] private int _costOwned = 0;
    [ObservableProperty] private int _costCount = 1;
    [ObservableProperty] private double _costCurrency = 1000;

    [ObservableProperty] private string _costNextResult = "";
    [ObservableProperty] private string _costBulkResult = "";
    [ObservableProperty] private string _costMaxBuyResult = "";

    #endregion

    #region DPS 계산 탭

    [ObservableProperty] private double _dpsBaseDamage = 100;
    [ObservableProperty] private double _dpsCritRate = 25;
    [ObservableProperty] private double _dpsCritDamage = 200;

    [ObservableProperty] private string _dpsResult = "";
    [ObservableProperty] private string _dpsIncreaseResult = "";

    #endregion

    #region 행운 계산 탭

    [ObservableProperty] private double _luckValue = 0;

    [ObservableProperty] private string _luckCommonResult = "";
    [ObservableProperty] private string _luckRareResult = "";
    [ObservableProperty] private string _luckLegendaryResult = "";

    #endregion

    #region 프레스티지 탭

    [ObservableProperty] private double _prestigeCurrentMult = 1.0;
    [ObservableProperty] private double _prestigeGain = 0.5;

    [ObservableProperty] private string _prestigeNewMultResult = "";
    [ObservableProperty] private string _prestigeSpeedResult = "";
    [ObservableProperty] private string _prestigeRecommendResult = "";

    #endregion

    #region 제너레이터 비교 탭

    [ObservableProperty]
    private ObservableCollection<GeneratorItem> _generators = new();

    [ObservableProperty]
    private double _generatorCurrency = 1000;

    [ObservableProperty]
    private ObservableCollection<GeneratorResultItem> _generatorResults = new();

    #endregion

    #region 밸런스 체크 탭

    [ObservableProperty] private int _balanceLevel = 10;
    [ObservableProperty] private double _balanceBaseCost = 10;
    [ObservableProperty] private double _balanceBaseProduction = 1;
    [ObservableProperty] private double _balanceCostGrowth = 1.08;
    [ObservableProperty] private double _balanceProductionGrowth = 1.05;
    [ObservableProperty] private int _balanceFromLevel = 0;
    [ObservableProperty] private int _balanceToLevel = 50;
    [ObservableProperty] private int _balanceStep = 5;

    [ObservableProperty] private string _balanceGradeResult = "";
    [ObservableProperty] private string _balancePaybackResult = "";
    [ObservableProperty] private string _balanceRecommendResult = "";

    [ObservableProperty]
    private ObservableCollection<BalanceResultItem> _balanceResults = new();

    #endregion

    #region 레벨 시뮬레이션 탭

    [ObservableProperty] private int _simFromLevel = 0;
    [ObservableProperty] private int _simToLevel = 20;
    [ObservableProperty] private int _simStep = 1;
    [ObservableProperty] private double _simBaseValue = 100;
    [ObservableProperty] private double _simGrowthRate = 1.08;
    [ObservableProperty] private double _simCostBase = 10;

    [ObservableProperty]
    private ObservableCollection<SimResultItem> _simResults = new();

    #endregion

    #region 민감도 분석 탭

    [ObservableProperty] private double _sensPhysicalDamage = 10;
    [ObservableProperty] private double _sensMagicDamage = 10;
    [ObservableProperty] private double _sensDamageMultiplier = 1.0;
    [ObservableProperty] private double _sensCritRate = 5;
    [ObservableProperty] private double _sensCritDamage = 150;
    [ObservableProperty] private double _sensAttackSpeed = 1.0;
    [ObservableProperty] private double _sensDeltaPercent = 5.0;

    [ObservableProperty] private string _sensBaseScoreResult = "";

    [ObservableProperty]
    private ObservableCollection<SensitivityResultItem> _sensitivityResults = new();

    #endregion

    #region 난이도 곡선 탭

    [ObservableProperty] private int _diffTotalStages = 100;
    [ObservableProperty] private double _diffBaseHp = 100;
    [ObservableProperty] private double _diffBaseAttack = 10;
    [ObservableProperty] private double _diffHpGrowthRate = 1.08;
    [ObservableProperty] private double _diffAttackGrowthRate = 1.05;
    [ObservableProperty] private int _diffChapterLength = 10;
    [ObservableProperty] private double _diffChapterMultiplier = 1.15;
    [ObservableProperty] private int _diffBossEvery = 10;
    [ObservableProperty] private double _diffBossMultiplier = 3.0;

    [ObservableProperty] private double _playerBaseStats = 50;
    [ObservableProperty] private double _playerGrowthRate = 1.10;
    [ObservableProperty] private double _playerPrestigeMultiplier = 1.0;

    [ObservableProperty]
    private ObservableCollection<DifficultyResultItem> _difficultyResults = new();

    [ObservableProperty]
    private ObservableCollection<BalanceAnalysisResultItem> _balanceAnalysisResults = new();

    #endregion

    public MainViewModel()
    {
        LoadStats();
        InitializeGenerators();
    }

    private void LoadStats()
    {
        try
        {
            var csvPath = Path.Combine(AppContext.BaseDirectory, "Data", "stats.csv");
            if (!File.Exists(csvPath))
            {
                csvPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "stats.csv");
            }

            if (File.Exists(csvPath))
            {
                var statService = new StatService(csvPath);
                Stats = new ObservableCollection<StatData>(statService.GetAllStats());
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"스탯 데이터 로드 실패: {ex.Message}", "오류", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void InitializeGenerators()
    {
        Generators = new ObservableCollection<GeneratorItem>
        {
            new() { Name = "광부", BaseCost = 10, BaseIncome = 1, GrowthRate = 1.07, Owned = 5 },
            new() { Name = "농부", BaseCost = 100, BaseIncome = 5, GrowthRate = 1.08, Owned = 3 },
            new() { Name = "대장장이", BaseCost = 1000, BaseIncome = 25, GrowthRate = 1.09, Owned = 1 },
            new() { Name = "마법사", BaseCost = 10000, BaseIncome = 100, GrowthRate = 1.10, Owned = 0 }
        };
    }

    #region 비용 계산 Commands

    [RelayCommand]
    private void CalculateCost()
    {
        var nextCost = BalanceCalculator.CalculateNextCost(CostBase, CostRate, CostOwned);
        var bulkCost = BalanceCalculator.CalculateBulkCost(CostBase, CostRate, CostOwned, CostCount);
        var maxBuy = BalanceCalculator.CalculateMaxBuy(CostBase, CostRate, CostOwned, CostCurrency);

        CostNextResult = $"{nextCost:N2}";
        CostBulkResult = $"{bulkCost:N2}";
        CostMaxBuyResult = $"{maxBuy}개 (비용: {BalanceCalculator.CalculateBulkCost(CostBase, CostRate, CostOwned, maxBuy):N2})";
    }

    [RelayCommand]
    private void ApplyStatToCost()
    {
        if (SelectedStat != null)
        {
            CostRate = SelectedStat.GrowthRate;
        }
    }

    #endregion

    #region DPS 계산 Commands

    [RelayCommand]
    private void CalculateDps()
    {
        var dps = BalanceCalculator.CalculateExpectedDps(DpsBaseDamage, DpsCritRate, DpsCritDamage);
        var increase = (dps / DpsBaseDamage - 1) * 100;

        DpsResult = $"{dps:N2}";
        DpsIncreaseResult = $"+{increase:N2}%";
    }

    #endregion

    #region 행운 계산 Commands

    [RelayCommand]
    private void CalculateLuck()
    {
        var (common, rare, legendary) = BalanceCalculator.CalculateDropRates(LuckValue);

        LuckCommonResult = $"{common:N2}%";
        LuckRareResult = $"{rare:N2}%";
        LuckLegendaryResult = $"{legendary:N2}%";
    }

    #endregion

    #region 프레스티지 Commands

    [RelayCommand]
    private void CalculatePrestige()
    {
        var result = BalanceCalculator.CalculatePrestige(PrestigeCurrentMult, PrestigeGain);

        PrestigeNewMultResult = $"{result.NewMultiplier:N2}x";
        PrestigeSpeedResult = $"{result.SpeedIncrease:N2}x ({result.EfficiencyGain:N1}% 증가)";
        PrestigeRecommendResult = result.RecommendPrestige ? "추천: 프레스티지 하세요!" : "대기: 더 모으세요";
    }

    #endregion

    #region 제너레이터 비교 Commands

    [RelayCommand]
    private void CompareGenerators()
    {
        var generatorInfos = Generators.Select(g => new BalanceCalculator.GeneratorInfo
        {
            Name = g.Name,
            BaseCost = g.BaseCost,
            BaseIncome = g.BaseIncome,
            GrowthRate = g.GrowthRate,
            Owned = g.Owned
        }).ToList();

        var results = BalanceCalculator.CompareGenerators(generatorInfos, GeneratorCurrency);

        GeneratorResults = new ObservableCollection<GeneratorResultItem>(
            results.Select(r => new GeneratorResultItem
            {
                Name = r.Name,
                Owned = r.Owned,
                NextCost = r.NextCost,
                IncomeGain = r.IncomeGain,
                Efficiency = r.Efficiency,
                MaxBuy = r.MaxBuy,
                CanAfford = r.CanAfford,
                IsRecommended = r.IsRecommended
            }));
    }

    [RelayCommand]
    private void AddGenerator()
    {
        Generators.Add(new GeneratorItem
        {
            Name = $"제너레이터 {Generators.Count + 1}",
            BaseCost = 100,
            BaseIncome = 10,
            GrowthRate = 1.08,
            Owned = 0
        });
    }

    #endregion

    #region 밸런스 체크 Commands

    [RelayCommand]
    private void CheckBalance()
    {
        var result = BalanceCalculator.CheckBalance(
            BalanceLevel, BalanceBaseCost, BalanceBaseProduction,
            BalanceCostGrowth, BalanceProductionGrowth);

        BalanceGradeResult = result.BalanceGrade;
        BalancePaybackResult = $"{result.PaybackTime:N1}초";
        BalanceRecommendResult = result.Recommendation;
    }

    [RelayCommand]
    private void CheckBalanceRange()
    {
        var results = BalanceCalculator.CheckBalanceRange(
            BalanceFromLevel, BalanceToLevel, BalanceStep,
            BalanceBaseCost, BalanceBaseProduction,
            BalanceCostGrowth, BalanceProductionGrowth);

        BalanceResults = new ObservableCollection<BalanceResultItem>(
            results.Select(r => new BalanceResultItem
            {
                Level = r.Level,
                Cost = r.Cost,
                Production = r.Production,
                PaybackTime = r.PaybackTime,
                Grade = r.BalanceGrade
            }));
    }

    #endregion

    #region 레벨 시뮬레이션 Commands

    [RelayCommand]
    private void RunSimulation()
    {
        var results = new List<SimResultItem>();
        double previousValue = 0;
        double cumulativeCost = 0;

        for (int level = SimFromLevel; level <= SimToLevel; level += SimStep)
        {
            var value = BalanceCalculator.CalculateStatAtLevel(SimBaseValue, SimGrowthRate, level);
            var nextCost = BalanceCalculator.CalculateNextCost(SimCostBase, SimGrowthRate, level);

            if (level > SimFromLevel)
            {
                cumulativeCost += BalanceCalculator.CalculateBulkCost(
                    SimCostBase, SimGrowthRate, level - SimStep, SimStep);
            }

            var increase = level > SimFromLevel && previousValue > 0
                ? (value / previousValue - 1) * 100
                : 0;

            results.Add(new SimResultItem
            {
                Level = level,
                Value = value,
                NextCost = nextCost,
                CumulativeCost = cumulativeCost,
                Increase = increase
            });

            previousValue = value;
        }

        SimResults = new ObservableCollection<SimResultItem>(results);
    }

    [RelayCommand]
    private void ApplyStatToSim()
    {
        if (SelectedStat != null)
        {
            SimBaseValue = SelectedStat.BaseValue;
            SimGrowthRate = SelectedStat.GrowthRate;
        }
    }

    #endregion

    #region 민감도 분석 Commands

    [RelayCommand]
    private void AnalyzeSensitivity()
    {
        var baselineStats = new Dictionary<string, double>
        {
            ["물리 데미지"] = SensPhysicalDamage,
            ["마법 데미지"] = SensMagicDamage,
            ["데미지량 배율"] = SensDamageMultiplier,
            ["치명타 확률"] = SensCritRate,
            ["치명타 피해 배율"] = SensCritDamage,
            ["공격 속도"] = SensAttackSpeed
        };

        var result = BalanceCalculator.AnalyzeStatSensitivity(
            baselineStats,
            BalanceCalculator.DefaultDpsScoreFunction,
            SensDeltaPercent);

        SensBaseScoreResult = $"{result.BaseScore:N2}";

        SensitivityResults = new ObservableCollection<SensitivityResultItem>(
            result.Sensitivities.Select(s => new SensitivityResultItem
            {
                StatName = s.StatName,
                BaseValue = s.BaseValue,
                Sensitivity = s.Sensitivity,
                ContributionPercent = s.ContributionPercent,
                ScoreOnIncrease = s.ScoreOnIncrease,
                ScoreOnDecrease = s.ScoreOnDecrease
            }));
    }

    [RelayCommand]
    private void ApplyStatsToSensitivity()
    {
        // 현재 스탯 데이터에서 공격 관련 스탯 적용
        var physDmg = Stats.FirstOrDefault(s => s.Id == "A05");
        var magDmg = Stats.FirstOrDefault(s => s.Id == "A06");
        var dmgMult = Stats.FirstOrDefault(s => s.Id == "A01");
        var critRate = Stats.FirstOrDefault(s => s.Id == "A02");
        var critDmg = Stats.FirstOrDefault(s => s.Id == "A03");
        var atkSpd = Stats.FirstOrDefault(s => s.Id == "A04");

        if (physDmg != null) SensPhysicalDamage = physDmg.BaseValue;
        if (magDmg != null) SensMagicDamage = magDmg.BaseValue;
        if (dmgMult != null) SensDamageMultiplier = dmgMult.BaseValue;
        if (critRate != null) SensCritRate = critRate.BaseValue;
        if (critDmg != null) SensCritDamage = critDmg.BaseValue;
        if (atkSpd != null) SensAttackSpeed = atkSpd.BaseValue;
    }

    #endregion

    #region 난이도 곡선 Commands

    [RelayCommand]
    private void GenerateDifficultyCurve()
    {
        var difficultyPoints = BalanceCalculator.GenerateDifficultyCurve(
            DiffTotalStages,
            DiffBaseHp,
            DiffBaseAttack,
            DiffHpGrowthRate,
            DiffAttackGrowthRate,
            DiffChapterLength,
            DiffChapterMultiplier,
            DiffBossEvery,
            DiffBossMultiplier);

        DifficultyResults = new ObservableCollection<DifficultyResultItem>(
            difficultyPoints.Select(p => new DifficultyResultItem
            {
                Stage = p.Stage,
                Chapter = p.Chapter,
                Hp = p.Hp,
                Attack = p.Attack,
                Difficulty = p.Difficulty,
                IsBoss = p.IsBoss,
                GrowthPercent = p.GrowthFromPrevious
            }));
    }

    [RelayCommand]
    private void AnalyzeDifficultyBalance()
    {
        var difficultyPoints = BalanceCalculator.GenerateDifficultyCurve(
            DiffTotalStages,
            DiffBaseHp,
            DiffBaseAttack,
            DiffHpGrowthRate,
            DiffAttackGrowthRate,
            DiffChapterLength,
            DiffChapterMultiplier,
            DiffBossEvery,
            DiffBossMultiplier);

        var playerPoints = BalanceCalculator.GeneratePlayerGrowthCurve(
            DiffTotalStages,
            PlayerBaseStats,
            PlayerGrowthRate,
            PlayerPrestigeMultiplier);

        var balancePoints = BalanceCalculator.AnalyzeDifficultyBalance(difficultyPoints, playerPoints);

        BalanceAnalysisResults = new ObservableCollection<BalanceAnalysisResultItem>(
            balancePoints.Select(p => new BalanceAnalysisResultItem
            {
                Stage = p.Stage,
                Difficulty = p.Difficulty,
                PlayerPower = p.PlayerPower,
                PowerRatio = p.PowerRatio,
                BalanceStatus = p.BalanceStatus,
                IsBoss = p.IsBoss
            }));
    }

    #endregion
}

#region Helper Classes

public class GeneratorItem : ObservableObject
{
    private string _name = "";
    private double _baseCost;
    private double _baseIncome;
    private double _growthRate;
    private int _owned;

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public double BaseCost { get => _baseCost; set => SetProperty(ref _baseCost, value); }
    public double BaseIncome { get => _baseIncome; set => SetProperty(ref _baseIncome, value); }
    public double GrowthRate { get => _growthRate; set => SetProperty(ref _growthRate, value); }
    public int Owned { get => _owned; set => SetProperty(ref _owned, value); }
}

public class GeneratorResultItem
{
    public string Name { get; set; } = "";
    public int Owned { get; set; }
    public double NextCost { get; set; }
    public double IncomeGain { get; set; }
    public double Efficiency { get; set; }
    public int MaxBuy { get; set; }
    public bool CanAfford { get; set; }
    public bool IsRecommended { get; set; }

    public string EfficiencyDisplay => $"{Efficiency:F6}";
    public string RecommendDisplay => IsRecommended ? "★ 추천" : "";
}

public class BalanceResultItem
{
    public int Level { get; set; }
    public double Cost { get; set; }
    public double Production { get; set; }
    public double PaybackTime { get; set; }
    public string Grade { get; set; } = "";
}

public class SimResultItem
{
    public int Level { get; set; }
    public double Value { get; set; }
    public double NextCost { get; set; }
    public double CumulativeCost { get; set; }
    public double Increase { get; set; }

    public string IncreaseDisplay => Increase > 0 ? $"+{Increase:N1}%" : "-";
}

public class SensitivityResultItem
{
    public string StatName { get; set; } = "";
    public double BaseValue { get; set; }
    public double Sensitivity { get; set; }
    public double ContributionPercent { get; set; }
    public double ScoreOnIncrease { get; set; }
    public double ScoreOnDecrease { get; set; }

    public string ContributionDisplay => $"{ContributionPercent:N1}%";
    public string SensitivityDisplay => $"{Sensitivity:N4}";
}

public class DifficultyResultItem
{
    public int Stage { get; set; }
    public int Chapter { get; set; }
    public double Hp { get; set; }
    public double Attack { get; set; }
    public double Difficulty { get; set; }
    public bool IsBoss { get; set; }
    public double GrowthPercent { get; set; }

    public string BossDisplay => IsBoss ? "★ BOSS" : "";
    public string GrowthDisplay => GrowthPercent > 0 ? $"+{GrowthPercent:N1}%" : "-";
}

public class BalanceAnalysisResultItem
{
    public int Stage { get; set; }
    public double Difficulty { get; set; }
    public double PlayerPower { get; set; }
    public double PowerRatio { get; set; }
    public string BalanceStatus { get; set; } = "";
    public bool IsBoss { get; set; }

    public string RatioDisplay => $"{PowerRatio:N2}x";
    public string BossDisplay => IsBoss ? "★" : "";
}

#endregion
