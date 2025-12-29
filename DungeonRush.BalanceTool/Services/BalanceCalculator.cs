namespace DungeonRush.BalanceTool.Services;

public static class BalanceCalculator
{
    /// <summary>
    /// 다음 구매 비용 계산: cost_next = cost_base × (growth_rate)^owned
    /// </summary>
    public static double CalculateNextCost(double baseCost, double growthRate, int owned)
    {
        return baseCost * Math.Pow(growthRate, owned);
    }

    /// <summary>
    /// 대량 구매 비용: bulk_cost = base × (rate^owned × (rate^count - 1)) / (rate - 1)
    /// </summary>
    public static double CalculateBulkCost(double baseCost, double growthRate, int owned, int count)
    {
        if (Math.Abs(growthRate - 1.0) < 0.0001)
        {
            return baseCost * count;
        }

        double rateOwned = Math.Pow(growthRate, owned);
        double rateCount = Math.Pow(growthRate, count);
        return baseCost * (rateOwned * (rateCount - 1)) / (growthRate - 1);
    }

    /// <summary>
    /// 최대 구매 가능 수량: max_buy = floor(log((currency×(rate-1))/(base×rate^owned) + 1) / log(rate))
    /// </summary>
    public static int CalculateMaxBuy(double baseCost, double growthRate, int owned, double currency)
    {
        if (Math.Abs(growthRate - 1.0) < 0.0001)
        {
            return (int)Math.Floor(currency / baseCost);
        }

        double rateOwned = Math.Pow(growthRate, owned);
        double inner = (currency * (growthRate - 1)) / (baseCost * rateOwned) + 1;

        if (inner <= 0) return 0;

        return (int)Math.Floor(Math.Log(inner) / Math.Log(growthRate));
    }

    /// <summary>
    /// 생산량 계산: production = (base_production × owned) × multipliers
    /// </summary>
    public static double CalculateProduction(double baseProduction, int owned, double multiplier = 1.0)
    {
        return baseProduction * owned * multiplier;
    }

    /// <summary>
    /// 기대 DPS: 기본DPS × (1 + 치확% × (치피배율 - 1))
    /// </summary>
    public static double CalculateExpectedDps(double baseDamage, double critRate, double critDamageMultiplier)
    {
        // critRate는 0-100 범위의 퍼센트 값
        double critRateDecimal = critRate / 100.0;
        return baseDamage * (1 + critRateDecimal * (critDamageMultiplier / 100.0 - 1));
    }

    /// <summary>
    /// 희귀 가중치: 9 × (1 + 0.02 × LUK)
    /// </summary>
    public static double CalculateRareWeight(double luck)
    {
        return 9 * (1 + 0.02 * luck);
    }

    /// <summary>
    /// 전설 가중치: 1 × (1 + 0.01 × LUK)
    /// </summary>
    public static double CalculateLegendaryWeight(double luck)
    {
        return 1 * (1 + 0.01 * luck);
    }

    /// <summary>
    /// 희귀/전설 확률 계산 (일반 가중치 = 90 고정)
    /// </summary>
    public static (double common, double rare, double legendary) CalculateDropRates(double luck)
    {
        double commonWeight = 90;
        double rareWeight = CalculateRareWeight(luck);
        double legendaryWeight = CalculateLegendaryWeight(luck);
        double totalWeight = commonWeight + rareWeight + legendaryWeight;

        return (
            commonWeight / totalWeight * 100,
            rareWeight / totalWeight * 100,
            legendaryWeight / totalWeight * 100
        );
    }

    /// <summary>
    /// 시전속도 적용: 캐스트시간 × (1 / (1 + 시전속도%))
    /// </summary>
    public static double CalculateCastTime(double baseCastTime, double castSpeedPercent)
    {
        return baseCastTime * (1.0 / (1 + castSpeedPercent / 100.0));
    }

    /// <summary>
    /// 쿨감 적용: 쿨타임 × (1 - 쿨감%)
    /// </summary>
    public static double CalculateCooldown(double baseCooldown, double cooldownReductionPercent)
    {
        return baseCooldown * (1 - cooldownReductionPercent / 100.0);
    }

    /// <summary>
    /// 레벨별 스탯 값 계산
    /// </summary>
    public static double CalculateStatAtLevel(double baseValue, double growthRate, int level)
    {
        return baseValue * Math.Pow(growthRate, level);
    }

    #region 프레스티지 시뮬레이션

    /// <summary>
    /// 프레스티지 후 진행 속도 비교
    /// </summary>
    public static PrestigeResult CalculatePrestige(double currentMultiplier, double prestigeGain)
    {
        double newMultiplier = currentMultiplier + prestigeGain;
        double speedIncrease = newMultiplier / currentMultiplier;
        double efficiencyGain = (speedIncrease - 1) * 100;

        return new PrestigeResult
        {
            CurrentMultiplier = currentMultiplier,
            PrestigeGain = prestigeGain,
            NewMultiplier = newMultiplier,
            SpeedIncrease = speedIncrease,
            EfficiencyGain = efficiencyGain,
            RecommendPrestige = efficiencyGain >= 25 // 25% 이상 증가시 추천
        };
    }

    public class PrestigeResult
    {
        public double CurrentMultiplier { get; set; }
        public double PrestigeGain { get; set; }
        public double NewMultiplier { get; set; }
        public double SpeedIncrease { get; set; }
        public double EfficiencyGain { get; set; }
        public bool RecommendPrestige { get; set; }
    }

    #endregion

    #region 제너레이터 비교

    /// <summary>
    /// 제너레이터 효율 계산 (income:cost 비율)
    /// </summary>
    public static GeneratorEfficiency CalculateGeneratorEfficiency(
        string name, double baseCost, double baseIncome, double growthRate, int owned, double currency)
    {
        double nextCost = CalculateNextCost(baseCost, growthRate, owned);
        double currentIncome = CalculateProduction(baseIncome, owned);
        double nextIncome = CalculateProduction(baseIncome, owned + 1);
        double incomeGain = nextIncome - currentIncome;
        double efficiency = incomeGain / nextCost;
        int maxBuy = CalculateMaxBuy(baseCost, growthRate, owned, currency);

        return new GeneratorEfficiency
        {
            Name = name,
            Owned = owned,
            NextCost = nextCost,
            CurrentIncome = currentIncome,
            IncomeGain = incomeGain,
            Efficiency = efficiency,
            MaxBuy = maxBuy,
            CanAfford = currency >= nextCost
        };
    }

    /// <summary>
    /// 여러 제너레이터 비교하여 최적 추천
    /// </summary>
    public static List<GeneratorEfficiency> CompareGenerators(
        List<GeneratorInfo> generators, double currency)
    {
        var results = generators
            .Select(g => CalculateGeneratorEfficiency(
                g.Name, g.BaseCost, g.BaseIncome, g.GrowthRate, g.Owned, currency))
            .OrderByDescending(e => e.Efficiency)
            .ToList();

        // 1등에 추천 표시
        if (results.Count > 0 && results[0].CanAfford)
        {
            results[0].IsRecommended = true;
        }

        return results;
    }

    public class GeneratorInfo
    {
        public string Name { get; set; } = string.Empty;
        public double BaseCost { get; set; }
        public double BaseIncome { get; set; }
        public double GrowthRate { get; set; }
        public int Owned { get; set; }
    }

    public class GeneratorEfficiency
    {
        public string Name { get; set; } = string.Empty;
        public int Owned { get; set; }
        public double NextCost { get; set; }
        public double CurrentIncome { get; set; }
        public double IncomeGain { get; set; }
        public double Efficiency { get; set; }
        public int MaxBuy { get; set; }
        public bool CanAfford { get; set; }
        public bool IsRecommended { get; set; }
    }

    #endregion

    #region 밸런스 체크

    /// <summary>
    /// 레벨별 밸런스 분석
    /// </summary>
    public static BalanceCheckResult CheckBalance(
        int level, double baseCost, double baseProduction, double costGrowthRate, double productionGrowthRate)
    {
        double cost = CalculateStatAtLevel(baseCost, costGrowthRate, level);
        double production = CalculateStatAtLevel(baseProduction, productionGrowthRate, level);
        double paybackTime = cost / production;
        double costProductionRatio = cost / production;

        // 밸런스 등급 계산
        string balanceGrade;
        string recommendation;

        if (paybackTime < 10)
        {
            balanceGrade = "매우 쉬움";
            recommendation = "비용 증가 또는 생산량 감소 필요";
        }
        else if (paybackTime < 30)
        {
            balanceGrade = "쉬움";
            recommendation = "약간의 난이도 조정 고려";
        }
        else if (paybackTime < 60)
        {
            balanceGrade = "적정";
            recommendation = "밸런스 양호";
        }
        else if (paybackTime < 120)
        {
            balanceGrade = "어려움";
            recommendation = "생산량 증가 또는 비용 감소 고려";
        }
        else
        {
            balanceGrade = "매우 어려움";
            recommendation = "즉각적인 밸런스 조정 필요";
        }

        return new BalanceCheckResult
        {
            Level = level,
            Cost = cost,
            Production = production,
            PaybackTime = paybackTime,
            CostProductionRatio = costProductionRatio,
            BalanceGrade = balanceGrade,
            Recommendation = recommendation
        };
    }

    /// <summary>
    /// 레벨 구간 밸런스 분석
    /// </summary>
    public static List<BalanceCheckResult> CheckBalanceRange(
        int fromLevel, int toLevel, int step,
        double baseCost, double baseProduction, double costGrowthRate, double productionGrowthRate)
    {
        var results = new List<BalanceCheckResult>();

        for (int level = fromLevel; level <= toLevel; level += step)
        {
            results.Add(CheckBalance(level, baseCost, baseProduction, costGrowthRate, productionGrowthRate));
        }

        return results;
    }

    public class BalanceCheckResult
    {
        public int Level { get; set; }
        public double Cost { get; set; }
        public double Production { get; set; }
        public double PaybackTime { get; set; }
        public double CostProductionRatio { get; set; }
        public string BalanceGrade { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
    }

    #endregion

    #region 민감도/기여도 분석 (Sensitivity Analysis)

    /// <summary>
    /// 스탯별 민감도 분석: 각 스탯이 최종 점수에 미치는 영향도 계산
    /// </summary>
    public static StatSensitivityResult AnalyzeStatSensitivity(
        IReadOnlyDictionary<string, double> baselineStats,
        Func<IReadOnlyDictionary<string, double>, double> scoreFunc,
        double deltaPercent = 5.0,
        double minDelta = 1e-9)
    {
        double baseScore = scoreFunc(baselineStats);
        var sensitivities = new List<StatSensitivity>();

        foreach (var kvp in baselineStats)
        {
            string statName = kvp.Key;
            double baseValue = kvp.Value;
            double delta = Math.Max(Math.Abs(baseValue * deltaPercent / 100.0), minDelta);

            // 증가 시 점수
            var increased = new Dictionary<string, double>(baselineStats) { [statName] = baseValue + delta };
            double scoreUp = scoreFunc(increased);

            // 감소 시 점수
            var decreased = new Dictionary<string, double>(baselineStats) { [statName] = baseValue - delta };
            double scoreDown = scoreFunc(decreased);

            // 민감도 = (점수 변화) / (스탯 변화)
            double sensitivity = (scoreUp - scoreDown) / (2 * delta);
            double contribution = Math.Abs(sensitivity * baseValue);

            sensitivities.Add(new StatSensitivity
            {
                StatName = statName,
                BaseValue = baseValue,
                Sensitivity = sensitivity,
                Contribution = contribution,
                ScoreOnIncrease = scoreUp,
                ScoreOnDecrease = scoreDown
            });
        }

        // 기여도 비율 계산
        double totalContribution = sensitivities.Sum(s => s.Contribution);
        foreach (var s in sensitivities)
        {
            s.ContributionPercent = totalContribution > 0 ? (s.Contribution / totalContribution) * 100 : 0;
        }

        return new StatSensitivityResult
        {
            BaseScore = baseScore,
            Sensitivities = sensitivities.OrderByDescending(s => s.ContributionPercent).ToList()
        };
    }

    /// <summary>
    /// 기본 DPS 점수 함수 (민감도 분석용 예제)
    /// </summary>
    public static double DefaultDpsScoreFunction(IReadOnlyDictionary<string, double> stats)
    {
        double baseDamage = stats.GetValueOrDefault("물리 데미지", 10) + stats.GetValueOrDefault("마법 데미지", 10);
        double damageMultiplier = stats.GetValueOrDefault("데미지량 배율", 1.0);
        double critRate = stats.GetValueOrDefault("치명타 확률", 5) / 100.0;
        double critDamage = stats.GetValueOrDefault("치명타 피해 배율", 150) / 100.0;
        double attackSpeed = stats.GetValueOrDefault("공격 속도", 1.0);

        double expectedDamage = baseDamage * damageMultiplier * (1 + critRate * (critDamage - 1));
        return expectedDamage * attackSpeed;
    }

    public class StatSensitivityResult
    {
        public double BaseScore { get; set; }
        public List<StatSensitivity> Sensitivities { get; set; } = new();
    }

    public class StatSensitivity
    {
        public string StatName { get; set; } = string.Empty;
        public double BaseValue { get; set; }
        public double Sensitivity { get; set; }
        public double Contribution { get; set; }
        public double ContributionPercent { get; set; }
        public double ScoreOnIncrease { get; set; }
        public double ScoreOnDecrease { get; set; }
    }

    #endregion

    #region 난이도 곡선 생성기 (Difficulty Curve Generator)

    /// <summary>
    /// 스테이지별 난이도 곡선 생성
    /// </summary>
    public static List<DifficultyPoint> GenerateDifficultyCurve(
        int totalStages,
        double baseHp,
        double baseAttack,
        double hpGrowthRate,
        double attackGrowthRate,
        int chapterLength = 10,
        double chapterMultiplier = 1.15,
        int bossEvery = 10,
        double bossMultiplier = 3.0,
        double hpWeight = 0.55,
        double attackWeight = 0.45,
        double smoothing = 0.0)
    {
        var points = new List<DifficultyPoint>();
        double? previousDifficulty = null;

        for (int stage = 1; stage <= totalStages; stage++)
        {
            // 기본 성장
            double hp = baseHp * Math.Pow(hpGrowthRate, stage - 1);
            double attack = baseAttack * Math.Pow(attackGrowthRate, stage - 1);

            // 챕터 보너스 (10스테이지마다)
            int chapter = (stage - 1) / chapterLength;
            double chapterBonus = Math.Pow(chapterMultiplier, chapter);
            hp *= chapterBonus;
            attack *= chapterBonus;

            // 보스 스테이지 체크
            bool isBoss = stage % bossEvery == 0;
            if (isBoss)
            {
                hp *= bossMultiplier;
                attack *= bossMultiplier;
            }

            // 난이도 점수 계산 (가중 평균)
            double difficulty = (hp * hpWeight) + (attack * attackWeight);

            // 스무딩 적용
            if (smoothing > 0 && previousDifficulty.HasValue)
            {
                difficulty = previousDifficulty.Value * smoothing + difficulty * (1 - smoothing);
            }

            points.Add(new DifficultyPoint
            {
                Stage = stage,
                Chapter = chapter + 1,
                Hp = hp,
                Attack = attack,
                Difficulty = difficulty,
                IsBoss = isBoss,
                GrowthFromPrevious = previousDifficulty.HasValue
                    ? (difficulty / previousDifficulty.Value - 1) * 100
                    : 0
            });

            previousDifficulty = difficulty;
        }

        return points;
    }

    /// <summary>
    /// 플레이어 성장 곡선 생성 (난이도와 비교용)
    /// </summary>
    public static List<PlayerGrowthPoint> GeneratePlayerGrowthCurve(
        int totalStages,
        double baseStats,
        double statsGrowthRate,
        double prestigeMultiplier = 1.0,
        int prestigeEvery = 50)
    {
        var points = new List<PlayerGrowthPoint>();
        double accumulatedPrestige = prestigeMultiplier;

        for (int stage = 1; stage <= totalStages; stage++)
        {
            // 프레스티지 보너스
            int prestigeCount = (stage - 1) / prestigeEvery;
            accumulatedPrestige = prestigeMultiplier * Math.Pow(1.25, prestigeCount);

            double power = baseStats * Math.Pow(statsGrowthRate, stage - 1) * accumulatedPrestige;

            points.Add(new PlayerGrowthPoint
            {
                Stage = stage,
                Power = power,
                PrestigeMultiplier = accumulatedPrestige
            });
        }

        return points;
    }

    /// <summary>
    /// 난이도 vs 플레이어 밸런스 분석
    /// </summary>
    public static List<BalanceAnalysisPoint> AnalyzeDifficultyBalance(
        List<DifficultyPoint> difficultyPoints,
        List<PlayerGrowthPoint> playerPoints)
    {
        var results = new List<BalanceAnalysisPoint>();

        for (int i = 0; i < Math.Min(difficultyPoints.Count, playerPoints.Count); i++)
        {
            var diff = difficultyPoints[i];
            var player = playerPoints[i];

            double ratio = player.Power / diff.Difficulty;
            string status;
            if (ratio > 1.5) status = "너무 쉬움";
            else if (ratio > 1.1) status = "쉬움";
            else if (ratio > 0.9) status = "적정";
            else if (ratio > 0.7) status = "어려움";
            else status = "매우 어려움";

            results.Add(new BalanceAnalysisPoint
            {
                Stage = diff.Stage,
                Difficulty = diff.Difficulty,
                PlayerPower = player.Power,
                PowerRatio = ratio,
                BalanceStatus = status,
                IsBoss = diff.IsBoss
            });
        }

        return results;
    }

    public class DifficultyPoint
    {
        public int Stage { get; set; }
        public int Chapter { get; set; }
        public double Hp { get; set; }
        public double Attack { get; set; }
        public double Difficulty { get; set; }
        public bool IsBoss { get; set; }
        public double GrowthFromPrevious { get; set; }
    }

    public class PlayerGrowthPoint
    {
        public int Stage { get; set; }
        public double Power { get; set; }
        public double PrestigeMultiplier { get; set; }
    }

    public class BalanceAnalysisPoint
    {
        public int Stage { get; set; }
        public double Difficulty { get; set; }
        public double PlayerPower { get; set; }
        public double PowerRatio { get; set; }
        public string BalanceStatus { get; set; } = string.Empty;
        public bool IsBoss { get; set; }
    }

    #endregion
}
