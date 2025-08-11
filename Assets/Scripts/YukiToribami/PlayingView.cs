using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PlayingView : MonoBehaviour
{
    [SerializeField] private GameObject targetInfoPanel;

    [SerializeField] private TMP_Text moneyText;

    [SerializeField] private Button checkButton;
    public Button CheckButton => checkButton;
    [SerializeField] private Button noCheckButton;
    public Button NoCheckButton => noCheckButton;

    /* 情報のテキストの配列 順番はname age gender species haveSpouse */
    /* followers fuelEfficiency basicSalary */
    /* workingHours sleepingHours goodMagicType magicCounts */
    /* posts mileage partyMembers job earnMoney outlays */
    [SerializeField] private TMP_Text[] infoTexts;

    public void SetDeclaredProfile(Profile declaredProfile)
    {
        /* declaredProfileの情報をstring型に全部変換して持つ */
        string[] infoArray = ConvertProfileToStringArray(declaredProfile);

        // 各情報を対応するテキストに設定
        for (int i = 0; i < infoTexts.Length; i++)
        {
            infoTexts[i].text = infoArray[i];
            infoTexts[i].color = Color.black; // 初期状態は黒色
        }
    }

    public void SetTrueProfile(List<int> changeIds, Profile actualProfile)
    {
        /* actualProfileの情報をstring型に全部変換して持つ */
        string[] infoArray = ConvertProfileToStringArray(actualProfile);

        /* 本当の情報を反映 */
        foreach (int id in changeIds)
        {
            if(infoTexts[id].text != infoArray[id]) // 申告情報と本当の情報が違う場合のみ更新
            {
                infoTexts[id].text = infoArray[id];
                infoTexts[id].color = Color.red; // 変更された情報は赤色にする
            }
        }
    }

    public void Initialize()
    {
        moneyText.text = "0";
    }

    public void UpdateMoneyDisplay(long money)
    {
        moneyText.text = money.ToString() + "円";
    }

    private string[] ConvertProfileToStringArray(Profile profile)
    {
        return new string[] {
            profile.Name,
            profile.Age.ToString(),
            profile.Gender.ToString(),
            profile.Species.ToString(),
            profile.HaveSpouse ? "いる" : "いない",
            profile.Followers.ToString(),
            GetFloatStr(profile.FuelEfficiency),
            GetFloatStr(profile.BasicSalary) + "万円",
            GetFloatStr(profile.WorkingHours) + "時間",
            GetFloatStr(profile.SleepingHours) + "時間",
            profile.GoodMagicType.ToString(),
            GetMagicCountsStr(profile.MagicCounts),
            profile.Posts.ToString(),
            GetFloatStr(profile.Mileage),
            GetPartyMembersStr(profile.PartyMembers),
            profile.Job.ToString(),
            GetOutlaysStr(profile.Outlays)
        };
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