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
    [SerializeField] private Job job;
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
    public Job Job => job;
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
        outlays = new List<OutLay>(source.outlays);
    }

    /* 内容が同じかどうか比較 */
    public bool IsSame(Profile other, List<ProfileFieldType> fieldsToCompare = null)
    {
        // 比較するフィールドが指定されていない場合はすべて比較
        if (fieldsToCompare == null || fieldsToCompare.Count == 0)
        {
            return IsSame(other);
        }

        // 指定されたフィールドのみ比較
        foreach (var field in fieldsToCompare)
        {
            switch (field)
            {
                case ProfileFieldType.Name: if (name != other.name) return false; break;
                case ProfileFieldType.Age: if (age != other.age) return false; break;
                case ProfileFieldType.Gender: if (gender != other.gender) return false; break;
                case ProfileFieldType.Species: if (species != other.species) return false; break;
                case ProfileFieldType.HaveSpouse: if (haveSpouse != other.haveSpouse) return false; break;
                case ProfileFieldType.Followers: if (followers != other.followers) return false; break;
                case ProfileFieldType.FuelEfficiency: if (fuelEfficiency != other.fuelEfficiency) return false; break;
                case ProfileFieldType.BasicSalary: if (basicSalary != other.basicSalary) return false; break;
                case ProfileFieldType.WorkingHours: if (workingHours != other.workingHours) return false; break;
                case ProfileFieldType.SleepingHours: if (sleepingHours != other.sleepingHours) return false; break;
                case ProfileFieldType.GoodMagicType: if (goodMagicType != other.goodMagicType) return false; break;
                case ProfileFieldType.MagicCounts: if (!magicCounts.SequenceEqual(other.magicCounts)) return false; break;
                case ProfileFieldType.Posts: if (posts != other.posts) return false; break;
                case ProfileFieldType.Mileage: if (mileage != other.mileage) return false; break;
                case ProfileFieldType.PartyMembers: if (!partyMembers.SequenceEqual(other.partyMembers)) return false; break;
                case ProfileFieldType.Job: if (job != other.job) return false; break;
                case ProfileFieldType.Outlays: if (!outlays.SequenceEqual(other.outlays)) return false; break;
            }
        }

        return true; // すべての指定されたフィールドが同じ場合はtrueを返す
    }

    /* すべてのフィールドが同じかどうか比較 */
    private bool IsSame(Profile other)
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
                outlays.SequenceEqual(other.outlays);
    }

    /* どのフィールドが異なるかを取得 */
    public List<ProfileFieldType> GetDifferentFields(Profile other)
    {
        var differentFields = new List<ProfileFieldType>();

        if (name != other.name) differentFields.Add(ProfileFieldType.Name);
        if (age != other.age) differentFields.Add(ProfileFieldType.Age);
        if (gender != other.gender) differentFields.Add(ProfileFieldType.Gender);
        if (species != other.species) differentFields.Add(ProfileFieldType.Species);
        if (haveSpouse != other.haveSpouse) differentFields.Add(ProfileFieldType.HaveSpouse);
        if (followers != other.followers) differentFields.Add(ProfileFieldType.Followers);
        if (fuelEfficiency != other.fuelEfficiency) differentFields.Add(ProfileFieldType.FuelEfficiency);
        if (basicSalary != other.basicSalary) differentFields.Add(ProfileFieldType.BasicSalary);
        if (workingHours != other.workingHours) differentFields.Add(ProfileFieldType.WorkingHours);
        if (sleepingHours != other.sleepingHours) differentFields.Add(ProfileFieldType.SleepingHours);
        if (goodMagicType != other.goodMagicType) differentFields.Add(ProfileFieldType.GoodMagicType);
        if (!magicCounts.SequenceEqual(other.magicCounts)) differentFields.Add(ProfileFieldType.MagicCounts);
        if (posts != other.posts) differentFields.Add(ProfileFieldType.Posts);
        if (mileage != other.mileage) differentFields.Add(ProfileFieldType.Mileage);
        if (!partyMembers.SequenceEqual(other.partyMembers)) differentFields.Add(ProfileFieldType.PartyMembers);
        if (job != other.job) differentFields.Add(ProfileFieldType.Job);
        if (!outlays.SequenceEqual(other.outlays)) differentFields.Add(ProfileFieldType.Outlays);

        return differentFields;
    }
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
    [SerializeField] private Job job;
    [SerializeField] private Gender gender;

    public Job Job => job;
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