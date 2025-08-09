using System.Collections.Generic;
using Unity.VisualScripting;

[System.Serializable]
public class Profile
{
    /* 基本情報 */
    public string Name { get; private set; }
    public int Age { get; private set; }
    public Gender Gender { get; private set; }
    public Species Species { get; private set; }
    public bool HaveSpouse { get; private set; }
    public int Followers { get; private set; }
    public float FuelEfficiency { get; private set; }
    public float BasicSalary { get; private set; }

    /* 申告情報 */
    public float WorkingHours { get; private set; }
    public float SleepingHours { get; private set; }
    public MagicType GoodMagicType { get; private set; }
    public List<MagicCount> MagicCounts { get; private set; } // 最大で3つまでしか格納しないようにする
    public int Posts { get; private set; }
    public List<PartyMember> PartyMembers { get; private set; }
    public JobType Job { get; private set; }
    public float EarnMoney { get; private set; }
    public List<string> Outlays { get; private set; } // 経費購入のリスト

    /* 初期化 */
    public Profile(string name, int age, Gender gender, Species species, bool haveSpouse, int followers, float fuelEfficiency, float basicSalary,
                    float workingHours, float sleepingHours, MagicType goodMagicType, List<MagicCount> magicCounts,
                    int posts, List<PartyMember> partyMembers, JobType job, float earnMoney, List<string> outlays)
    {
        /* 基本情報 */
        Name = name;
        Age = age;
        Gender = gender;
        Species = species;
        HaveSpouse = haveSpouse;
        Followers = followers;
        FuelEfficiency = fuelEfficiency;
        BasicSalary = basicSalary;

        /* 申告情報 */
        WorkingHours = workingHours;
        SleepingHours = sleepingHours;
        GoodMagicType = goodMagicType;
        MagicCounts = magicCounts;
        Posts = posts;
        PartyMembers = partyMembers;
        Job = job;
        EarnMoney = earnMoney;
        Outlays = outlays;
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
    public MagicType Type { get; }
    public int Count { get; }

    public MagicCount(MagicType type, int count)
    {
        Type = type;
        Count = count;
    }
}

[System.Serializable]
public struct PartyMember
{
    public JobType Job { get; }
    public Gender Gender { get; }

    public PartyMember(JobType job, Gender gender)
    {
        Job = job;
        Gender = gender;
    }
}