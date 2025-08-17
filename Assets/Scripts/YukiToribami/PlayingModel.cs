using System.Collections.Generic;
using R3;
using System;
using UnityEngine;
using System.Linq;

public class PlayingModel
{
    // 今調査している対象の情報
    private TargetData currentTarget;
    public TargetData CurrentTarget => currentTarget;

    // 現在の難易度
    private Difficulty currentDifficulty;
    public Difficulty CurrentDifficulty => currentDifficulty;

    // すでに調査した対象のIDリスト
    private HashSet<long> investigatedTargetIds;
    public IReadOnlyCollection<long> InvestigatedTargetIds => investigatedTargetIds;

    /* お金は最終的にPlayerModelで持つ */
    private readonly ReactiveProperty<long> getMoney;
    public ReadOnlyReactiveProperty<long> GetMoney => getMoney;

    private readonly TargetDataManager targetDataManager;

    private DifficultySettings difficultySettings;

    public PlayingModel(TargetDataManager targetDataManager, DifficultySettings difficultySettings)
    {
        // 初期化処理
        currentTarget = null;
        investigatedTargetIds = new HashSet<long>();
        getMoney = new ReactiveProperty<long>(0);
        this.targetDataManager = targetDataManager;
        this.difficultySettings = difficultySettings;
    }

    public void StartRound(Difficulty difficulty)
    {
        currentDifficulty = difficulty;
        currentTarget = ChooseTarget();
        if (currentTarget != null)
        {
            // 調査対象のIDを記録
            investigatedTargetIds.Add(currentTarget.TargetId);
        }
        else
        {
            Debug.LogWarning("No targets available for the selected difficulty.");
        }
    }

    private TargetData ChooseTarget()
    {
        // すべてのターゲットを取得
        IReadOnlyList<TargetData> allTargets = targetDataManager.GetAllTarget();
        if (allTargets.Count == 0) return null;

        // LINQのWhere句を使い、未調査のターゲットだけを絞り込む
        var candidates = allTargets
            .Where(target => !investigatedTargetIds.Contains(target.TargetId))
            .ToList();

        // ランダムにターゲットを選ぶ
        int randomIndex = UnityEngine.Random.Range(0, candidates.Count);
        return candidates[randomIndex];
    }

    public void ChangeMoney(long amount)
    {
        getMoney.Value += amount;
    }

    public void ResetModel()
    {
        currentTarget = null;
        investigatedTargetIds.Clear();
        getMoney.Value = 0;
    }

    /* 調査対象が嘘をついているかどうかを判断する */
    /* プレイヤーが真の情報を得ているかどうかは関係ない */
    public bool IsTargetLying()
    {
        // 申告情報と実際の情報を比較して、嘘をついているかどうかを判断
        var declaredProfile = currentTarget.DeclaredProfile;
        var actualProfile = currentTarget.ActualProfile;

        // 同じなら嘘をついていない 異なるなら嘘をついている
        // 難易度に応じて比較するフィールドを制限
        return !declaredProfile.IsSame(actualProfile, difficultySettings.GetMappingFor(currentDifficulty).containedFields);
    }

    /* ターゲットが払った金額と実際に払うべき金額を計算して、さらに払うべき金額を計算する 単位は円 */
    public long CalcAdditionalPay()
    {
        long paidAmount = calcNeedMoney(currentTarget.DeclaredProfile, currentDifficulty);
        long requiredAmount = calcNeedMoney(currentTarget.ActualProfile, currentDifficulty);

        // 差額を計算
        return (requiredAmount - paidAmount);
    }

    /* 払う必要のある金額を計算する */
    private long calcNeedMoney(Profile profile, Difficulty difficulty)
    {
        // 税金を宣言
        // 種族税
        float speciesTax = 0;
        // 職業税
        float jobTax = 0;
        // 所得税
        float incomeTax = 0;
        // 魔法税
        float magicTax = 0;
        // SNS税
        float snsTax = 0;
        // パーティー税
        float partyTax = 0;
        // 睡眠税
        float sleepTax = 0;
        // 独身税
        float noSpouseTax = 0;
        // (逆)年功序列税
        float ageTax = 0;
        // ガソリン税
        float gasolineTax = 0;

        // 計算すべき税金を取得
        var applicableTaxes = difficultySettings.GetMappingFor(difficulty).applicatableTaxes;

        // 順番に計算
        foreach (TaxType tax in applicableTaxes)
        {
            switch (tax)
            {
                case TaxType.SpeciesTax:
                    speciesTax = GetSpeciesTax(profile.Species);
                    break;
                case TaxType.JobTax:
                    jobTax = GetJobTax(profile.Job);
                    break;
                case TaxType.IncomeTax:
                    incomeTax = GetIncomeTax(profile.BasicSalary, profile.Outlays);
                    break;
                case TaxType.IncomeTaxWithoutOutlays:
                    incomeTax = GetIncomeTax(profile.BasicSalary, null);
                    break;
                case TaxType.MagicTax:
                    magicTax = GetMagicTax(profile.MagicCounts);
                    break;
                case TaxType.SnsTax:
                    snsTax = GetSnsTax(profile.Followers, profile.Posts);
                    break;
                case TaxType.PartyTax:
                    partyTax = GetPartyTax(profile.PartyMembers.Count);
                    break;
                case TaxType.SleepingTax:
                    sleepTax = GetSleepingTax(profile.SleepingHours);
                    break;
                case TaxType.NoSpouseTax:
                    noSpouseTax = GetNoSpouseTax(profile.HaveSpouse);
                    break;
                case TaxType.AgeTax:
                    ageTax = GetAgeTax(profile.Age);
                    break;
                case TaxType.GasolineTax:
                    gasolineTax = GetGasolineTax(profile.Mileage, profile.FuelEfficiency);
                    break;
            }
        }

        // とりあえず全部足して税額とする(単位は万円)
        float allTax = speciesTax + jobTax + incomeTax + magicTax + snsTax + partyTax + sleepTax + noSpouseTax + ageTax + gasolineTax;
        return (long)allTax; // 単位を円にするなら10000をかける
    }

    /* 種族税 */
    private float GetSpeciesTax(Species species)
    {
        const float HumanTax = 2;
        const float OrcTax = 5;
        const float ElfTax = 4;
        const float DragonTax = 1;
        const float GhostTax = 0;
        const float BeastHumanTax = 3;

        switch (species)
        {
            case Species.人間:
                return HumanTax;
            case Species.オーク:
                return OrcTax;
            case Species.エルフ:
                return ElfTax;
            case Species.ドラゴン:
                return DragonTax;
            case Species.ゴースト:
                return GhostTax;
            case Species.獣人:
                return BeastHumanTax;
            default:
                return 0;
        }
    }

    /* 職業税 */
    private float GetJobTax(Job job)
    {
        const float SalaryManTax = 2;
        const float CookTax = 3;
        const float PriestTax = 5;
        const float ArcherTax = 4;
        const float OrganizationTax = 10;
        const float MageTax = 1;
        const float WarriorTax = 2;
        const float SwordmanTax = 7;
        const float HobbyistTax = 15;

        switch (job)
        {
            case Job.サラリーマン:
                return SalaryManTax;
            case Job.料理人:
                return CookTax;
            case Job.僧侶:
                return PriestTax;
            case Job.アーチャー:
                return ArcherTax;
            case Job.闇の組織:
                return OrganizationTax;
            case Job.魔法使い:
                return MageTax;
            case Job.戦士:
                return WarriorTax;
            case Job.剣士:
                return SwordmanTax;
            case Job.遊び人:
                return HobbyistTax;
            default:
                return 0;
        }
    }

    /* 所得税 130以上で3, 400以上で5, 600以上で8, 1000以上で10 */
    private float GetIncomeTax(float income, IReadOnlyList<OutLay> outlays)
    {
        // 所得税は基本給から経費を引いた額に対して課税される
        float totalOutlay = 0;
        if (outlays != null)
        {
            foreach (var outlay in outlays)
            {
                totalOutlay += outlay.Cost;
            }
        }
        income -= totalOutlay;

        // 所得税の計算
        IReadOnlyList<float> IncomeTaxBrackets = new List<float> { 0, 130, 400, 600, 1000 };
        IReadOnlyList<float> IncomeTaxRates = new List<float> { 0, 3, 5, 8, 10 };

        float tax = 0;
        for (int i = 0; i < IncomeTaxBrackets.Count - 1; i++)
        {
            if (income >= IncomeTaxBrackets[i])
            {
                tax = IncomeTaxRates[i];
            }
        }
        return tax;
    }

    /* SNS税 */
    private float GetSnsTax(int followers, int posts)
    {
        const int FollowerUnit = 10; // 10人あたりで請求
        const float FollowerTax = 5;
        const int PostUnit = 10; // 10件あたりで請求
        const float PostTax = 5;

        int followerUnits = followers / FollowerUnit; // 0の可能性あり
        float followerTax = followerUnits * FollowerTax;

        int postUnits = posts / PostUnit; // 0の可能性あり
        float postTax = postUnits * PostTax;
        return followerTax + postTax;
    }

    /* 魔法税 */
    private float GetMagicTax(IReadOnlyList<MagicCount> magicCounts)
    {
        Dictionary<MagicType, int> magicTaxMap = new Dictionary<MagicType, int>
        {
            { MagicType.火, 5 },
            { MagicType.水, 1 },
            { MagicType.土, 2 },
            { MagicType.草, 1 },
            { MagicType.風, 4 },
            { MagicType.雷, 2 },
            { MagicType.光, 3 },
            { MagicType.闇, 20 }, // 無記載なので仮で20としておく
            { MagicType.氷, 3 },
            { MagicType.即死, 10 }
        };

        const int MagicCountUnit = 100; // 100回あたりで請求
        const float MagicCountTax = 5;

        // 使った魔法がないなら0
        if (magicCounts == null || magicCounts.Count == 0)
        {
            return 0;
        }

        int totalCount = 0;
        float totalTax = 0;
        // 属性ごとに税金を計算
        foreach (var magicCount in magicCounts)
        {
            totalCount += magicCount.Count;
            totalTax += magicCount.Count * magicTaxMap[magicCount.Type];
        }

        // 使った魔法の合計数に応じて税金を追加
        if (totalCount > 0)
        {
            int magicUnits = totalCount / MagicCountUnit; // 0の可能性あり
            totalTax += magicUnits * MagicCountTax;
        }
        return totalTax;
    }

    /* パーティー税 1人あたり2 */
    private float GetPartyTax(int partyMemberCount)
    {
        const int PartyUnit = 1; // 1人あたりで請求
        const float PartyTax = 2;

        // 明示的に切り捨てしておく
        return Mathf.Floor(partyMemberCount / PartyUnit) * PartyTax;
    }

    /* 睡眠税 6時間で3, 7時間で6, 8時間で9... */
    private float GetSleepingTax(float sleepingHours)
    {
        const float SleepBorder = 5; // 5時間を超えると請求の可能性あり
        const float SleepUnit = 1; // 1時間あたりで請求
        const float SleepTax = 3;

        if (sleepingHours > SleepBorder)
        {
            float overTime = sleepingHours - SleepBorder;
            int overTimeUnits = Mathf.FloorToInt(overTime / SleepUnit); // 何回分睡眠時間を超過したか？ 0の可能性もある
            return overTimeUnits * SleepTax;
        }
        return 0;
    }

    /* 独身税 */
    private float GetNoSpouseTax(bool haveSpouse)
    {
        const float NoSpouseTax = 10;

        if (!haveSpouse)
        {
            return NoSpouseTax;
        }
        return 0;
    }

    /* (逆)年功序列税 20歳で5, それ以降10歳ごとに+5 */
    private float GetAgeTax(int age)
    {
        const int AgeBorder = 20; // 20歳以上で請求
        const float AgeTaxBase = 5;
        const int AgeUnit = 10; // 10歳あたりで追加請求
        const float AgeTaxAdditional = 5;

        if (age >= AgeBorder)
        {
            int overAge = age - AgeBorder;
            int overAgeUnits = overAge / AgeUnit; // 0の可能性もある
            return AgeTaxBase + overAgeUnits * AgeTaxAdditional;
        }
        return 0;
    }

    private float GetGasolineTax(float mileage, float fuelEfficiency)
    {
        const float GasolineUnit = 1; // 1Lあたりで請求
        const float GasolineTax = 3;

        // 燃費が0以下なら税金はかからない(車未所持)
        if (fuelEfficiency <= 0)
        {
            return 0;
        }

        // ガソリン税の計算
        float gasolineConsumed = mileage / fuelEfficiency; // 消費したガソリン量(L)
        int distanceUnits = Mathf.FloorToInt(gasolineConsumed / GasolineUnit); // 何回分ガソリン税を請求するか？(0の可能性もある)
        return distanceUnits * GasolineTax;
    }
}
