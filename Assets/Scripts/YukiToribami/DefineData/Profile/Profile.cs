using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class Profile
{
    /* 定数 */
    const int MaxMagicCounts = 3;
    const int MaxPartyMembers = 3;
    const int MaxOutlays = 12;

    /* 基本情報 */
    [SerializeField] private string name;
    [SerializeField] private int age;
    [SerializeField] private Gender gender;
    [SerializeField] private Species species;
    [SerializeField] private bool haveSpouse;
    [SerializeField] private int followers;
    [SerializeField] private float fuelEfficiency;
    [SerializeField] private float basicSalary;

    /* 申告情報 */
    [SerializeField] private float workingHours;
    [SerializeField] private float sleepingHours;
    [SerializeField] private MagicType goodMagicType;
    [SerializeField] private List<MagicCount> magicCounts; // 最大で3つまで
    [SerializeField] private int posts;
    [SerializeField] private float mileage;
    [SerializeField] private List<PartyMember> partyMembers; // 最大で3人まで
    [SerializeField] private JobType job;
    [SerializeField] private float earnMoney;
    [SerializeField] private List<OutLay> outlays; // 経費購入のリスト

    /* プロパティ */
    // 基本情報のプロパティ
    public string Name => name;
    public int Age => age;
    public Gender Gender => gender;
    public Species Species => species;
    public bool HaveSpouse => haveSpouse;
    public int Followers => followers;
    public float FuelEfficiency => fuelEfficiency;
    public float BasicSalary => basicSalary;

    // 申告情報のプロパティ
    public float WorkingHours => workingHours;
    public float SleepingHours => sleepingHours;
    public MagicType GoodMagicType => goodMagicType;
    public IReadOnlyList<MagicCount> MagicCounts => magicCounts;
    public int Posts => posts;
    public float Mileage => mileage;
    public IReadOnlyList<PartyMember> PartyMembers => partyMembers;
    public JobType Job => job;
    public float EarnMoney => earnMoney;
    public IReadOnlyList<OutLay> Outlays => outlays;

    /* 要素数の制御 */
    public void ValidateListCounts()
    {
        if (magicCounts.Count > MaxMagicCounts)
        {
            magicCounts.RemoveRange(MaxMagicCounts, magicCounts.Count - MaxMagicCounts);
            Debug.LogWarning("MagicCountsの要素は3つまでです。超過分を削除しました。");
        }

        if (partyMembers.Count > MaxPartyMembers)
        {
            partyMembers.RemoveRange(MaxPartyMembers, partyMembers.Count - MaxPartyMembers);
            Debug.LogWarning("PartyMembersの要素は3つまでです。超過分を削除しました。");
        }

        if (outlays.Count > MaxOutlays)
        {
            outlays.RemoveRange(MaxOutlays, outlays.Count - MaxOutlays);
            Debug.LogWarning("Outlaysの要素は12個までです。超過分を削除しました。");
        }
    }

    /* 内容のコピー */
    public void CopyFrom(Profile source)
    {
        if (source == null) return;

        name = source.name;
        age = source.age;
        gender = source.gender;
        species = source.species;
        haveSpouse = source.haveSpouse;
        followers = source.followers;
        fuelEfficiency = source.fuelEfficiency;
        basicSalary = source.basicSalary;

        workingHours = source.workingHours;
        sleepingHours = source.sleepingHours;
        goodMagicType = source.goodMagicType;
        magicCounts = new List<MagicCount>(source.magicCounts);
        posts = source.posts;
        mileage = source.mileage;
        partyMembers = new List<PartyMember>(source.partyMembers);
        job = source.job;
        earnMoney = source.earnMoney;
        outlays = new List<OutLay>(source.outlays);
    }

    /* 内容が同じかどうか比較 */
    public bool IsSame(Profile other)
    {
        // nullならfalse
        if (other == null) return false;

        // すべて同じときだけtrueを返す
        return name == other.name &&
                age == other.age &&
                gender == other.gender &&
                species == other.species &&
                haveSpouse == other.haveSpouse &&
                followers == other.followers &&
                fuelEfficiency == other.fuelEfficiency &&
                basicSalary == other.basicSalary &&
                workingHours == other.workingHours &&
                sleepingHours == other.sleepingHours &&
                goodMagicType == other.goodMagicType &&
                magicCounts.SequenceEqual(other.magicCounts) &&
                posts == other.posts &&
                mileage == other.mileage &&
                partyMembers.SequenceEqual(other.partyMembers) &&
                job == other.job &&
                earnMoney == other.earnMoney &&
                outlays.SequenceEqual(other.outlays);
    }
}

public enum Gender
{
    男性 = 1,
    女性 = 2
}

public enum Species
{
    人間 = 1,
    オーク = 2,
    エルフ = 3,
    ドラゴン = 4,
    ゴースト = 5,
    獣人 = 6
}

public enum MagicType
{
    なし = 0,
    火 = 1,
    水 = 2,
    土 = 3,
    草 = 4,
    風 = 5,
    雷 = 6,
    光 = 7,
    闇 = 8,
    氷 = 9,
    即死 = 10
}

public enum JobType
{
    サラリーマン = 1,
    料理人 = 2,
    僧侶 = 3,
    アーチャー = 4,
    闇の組織 = 5,
    魔法使い = 6,
    戦士 = 7,
    剣士 = 8,
    遊び人 = 9
}

/* データをまとめるための構造体 */
[System.Serializable]
public struct MagicCount
{
    [SerializeField] private MagicType type;
    [SerializeField] private int count;

    public MagicType Type => type;
    public int Count => count;
}

[System.Serializable]
public struct PartyMember
{
    [SerializeField] private JobType job;
    [SerializeField] private Gender gender;

    public JobType Job => job;
    public Gender Gender => gender;
}

[System.Serializable]
public struct OutLay
{
    [SerializeField] private string name;
    [SerializeField] private int cost;

    public string Name => name;
    public int Cost => cost;
}