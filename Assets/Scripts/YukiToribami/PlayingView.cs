using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.VisualScripting;

public class PlayingView : MonoBehaviour
{
    [SerializeField] private GameObject targetInfoPanel;

    [SerializeField] private TMP_Text moneyText;

    [SerializeField] private Button checkButton;
    public Button CheckButton => checkButton;
    [SerializeField] private Button noCheckButton;
    public Button NoCheckButton => noCheckButton;

    /* InfoDisplay内にどんな情報を扱ってるかタグ付けしてあるので、順番は関係なし */
    [SerializeField] private List<InfoDisplay> allInfoDisplays;

    public void UpdateProfile(Profile profile, List<ProfileFieldType> visibleFields, List<ProfileFieldType> highlightedFields, List<ProfileFieldType> updateFields)
    {
        foreach (var display in allInfoDisplays)
        {
            // もし、今回表示する情報のリストに自分が含まれていたら
            // ハイライト、情報変更などを処理して表示
            if (visibleFields.Contains(display.FieldType))
            {
                // 情報変更
                if (updateFields.Contains(display.FieldType))
                {
                    display.SetText(GetTextForField(profile, display.FieldType)); // 情報をセット
                }

                // ハイライトするかどうか
                if (highlightedFields.Contains(display.FieldType))
                {
                    display.SetColor(Color.red);
                }
                else
                {
                    display.SetColor(Color.black);
                }

                display.SetActive(true);
            }
            else
            {
                display.SetActive(false);
            }
        }
    }

    public void RoundInit()
    {
        foreach (var display in allInfoDisplays)
        {
            display.ShowCheckBox();
        }
    }

    public void Initialize()
    {
        moneyText.text = "0";
        RoundInit();
    }

    public void UpdateMoneyDisplay(long money)
    {
        moneyText.text = money.ToString("N0") + "万円"; // カンマをつけるために、N0を指定
    }

    private string GetTextForField(Profile profile, ProfileFieldType fieldType)
    {
        switch (fieldType)
        {
            case ProfileFieldType.Name: return profile.Name;
            case ProfileFieldType.Age: return profile.Age.ToString();
            case ProfileFieldType.Gender: return profile.Gender.ToString();
            case ProfileFieldType.Species: return profile.Species.ToString();
            case ProfileFieldType.HaveSpouse: return profile.HaveSpouse ? "いる" : "いない"; // trueなら「いる」、falseなら「いない」
            case ProfileFieldType.Followers: return profile.Followers.ToString();
            case ProfileFieldType.FuelEfficiency: return GetFloatStr(profile.FuelEfficiency);
            case ProfileFieldType.BasicSalary: return GetFloatStr(profile.BasicSalary) + "万円";
            case ProfileFieldType.WorkingHours: return GetFloatStr(profile.WorkingHours) + "時間";
            case ProfileFieldType.SleepingHours: return GetFloatStr(profile.SleepingHours) + "時間";
            case ProfileFieldType.GoodMagicType: return profile.GoodMagicType.ToString();
            case ProfileFieldType.MagicCounts: return GetMagicCountsStr(profile.MagicCounts);
            case ProfileFieldType.Posts: return profile.Posts.ToString();
            case ProfileFieldType.Mileage: return GetFloatStr(profile.Mileage);
            case ProfileFieldType.PartyMembers: return GetPartyMembersStr(profile.PartyMembers);
            case ProfileFieldType.Job: return profile.Job.ToString();
            case ProfileFieldType.Outlays: return GetOutlaysStr(profile.Outlays);
            default: return "不明";
        }
    }

    private string GetFloatStr(float value)
    {
        return value.ToString("F2");
    }

    private string GetMagicCountsStr(IReadOnlyList<MagicCount> magicCounts)
    {
        string magicCountsText = "";
        if (magicCounts == null || magicCounts.Count == 0)
        {
            magicCountsText = "なし";
        }
        else
        {
            for (int i = 0; i < magicCounts.Count; i++)
            {
                magicCountsText += magicCounts[i].Type.ToString() + ": " + magicCounts[i].Count.ToString() + "\n";
            }
            magicCountsText = magicCountsText.TrimEnd('\n'); // 最後の改行を削除
        }

        return magicCountsText;
    }

    private string GetPartyMembersStr(IReadOnlyList<PartyMember> partyMembers)
    {
        string partyMembersText = "";
        if (partyMembers == null || partyMembers.Count == 0)
        {
            partyMembersText = "なし";
        }
        else
        {
            for (int i = 0; i < partyMembers.Count; i++)
            {
                partyMembersText += partyMembers[i].Job.ToString() + " (" + partyMembers[i].Gender.ToString() + ")\n";
            }
            partyMembersText = partyMembersText.TrimEnd('\n'); // 最後の改行を削除
        }

        return partyMembersText;
    }

    private string GetOutlaysStr(IReadOnlyList<OutLay> outlays)
    {
        string outlaysText = "";
        if (outlays == null || outlays.Count == 0)
        {
            outlaysText = "なし";
        }
        else
        {
            for (int i = 0; i < outlays.Count; i++)
            {
                outlaysText += outlays[i].Name + "\n";
            }
            outlaysText = outlaysText.TrimEnd('\n'); // 最後の改行を削除
        }

        return outlaysText;
    }
}