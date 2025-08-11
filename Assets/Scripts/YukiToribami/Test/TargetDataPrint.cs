using TMPro;
using UnityEngine;

public class TargetDataPrint : MonoBehaviour
{
    [SerializeField] private TargetDataManager targetDataManager;
    [SerializeField] private long testId = 1; // テスト用のID


    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text ageText;
    [SerializeField] private TMP_Text genderText;
    [SerializeField] private TMP_Text speciesText;
    [SerializeField] private TMP_Text haveSpouseText;
    [SerializeField] private TMP_Text followersText;
    [SerializeField] private TMP_Text fuelEfficiencyText;
    [SerializeField] private TMP_Text basicSalaryText;

    /* 申告情報 */
    [SerializeField] private TMP_Text workingHoursText;
    [SerializeField] private TMP_Text sleepingHoursText;
    [SerializeField] private TMP_Text goodMagicTypeText;
    [SerializeField] private TMP_Text magicCountsText;
    [SerializeField] private TMP_Text postsText;
    [SerializeField] private TMP_Text mileageText;
    [SerializeField] private TMP_Text partyMembersText;
    [SerializeField] private TMP_Text jobText;
    [SerializeField] private TMP_Text earnMoneyText;
    [SerializeField] private TMP_Text outlaysText;

    void Start()
    {
        long targetId = testId; // 取得したいターゲットのIDを指定
        if (targetDataManager != null)
        {
            var targetData = targetDataManager.GetTargetById(targetId);
            if (targetData != null)
            {
                var declaredProfile = targetData.DeclaredProfile;

                // 基本情報の表示
                nameText.text = declaredProfile.Name;
                ageText.text = declaredProfile.Age.ToString();
                genderText.text = declaredProfile.Gender.ToString();
                speciesText.text = declaredProfile.Species.ToString();
                haveSpouseText.text = declaredProfile.HaveSpouse ? "いる" : "いない";
                followersText.text = declaredProfile.Followers.ToString();
                fuelEfficiencyText.text = declaredProfile.FuelEfficiency.ToString("F2");
                basicSalaryText.text = declaredProfile.BasicSalary.ToString("F2") + "万円";

                // 申告情報の表示
                workingHoursText.text = declaredProfile.WorkingHours.ToString("F2") + "時間";
                sleepingHoursText.text = declaredProfile.SleepingHours.ToString("F2") + "時間";
                goodMagicTypeText.text = declaredProfile.GoodMagicType.ToString();
                
                if (declaredProfile.MagicCounts == null || declaredProfile.MagicCounts.Count == 0)
                {
                    magicCountsText.text = "なし";
                }
                else
                {
                    magicCountsText.text = "";
                    for (int i = 0; i < declaredProfile.MagicCounts.Count; i++)
                    {
                        magicCountsText.text += declaredProfile.MagicCounts[i].Type.ToString() + ": " + declaredProfile.MagicCounts[i].Count.ToString() + "\n";
                    }
                    magicCountsText.text = magicCountsText.text.TrimEnd('\n'); // 最後の改行を削除
                }

                postsText.text = declaredProfile.Posts.ToString();
                mileageText.text = declaredProfile.Mileage.ToString("F2");
                
                if (declaredProfile.PartyMembers == null || declaredProfile.PartyMembers.Count == 0)
                {
                    partyMembersText.text = "なし";
                }
                else
                {
                    partyMembersText.text = "";
                    for (int i = 0; i < declaredProfile.PartyMembers.Count; i++)
                    {
                        partyMembersText.text += declaredProfile.PartyMembers[i].Job.ToString() + " (" + declaredProfile.PartyMembers[i].Gender.ToString() + ")\n";
                    }
                    partyMembersText.text = partyMembersText.text.TrimEnd('\n'); // 最後の改行を削除
                }

                jobText.text = declaredProfile.Job.ToString();
                //earnMoneyText.text = declaredProfile.EarnMoney.ToString("F2") + "万円";
                
                if (declaredProfile.Outlays == null || declaredProfile.Outlays.Count == 0)
                {
                    outlaysText.text = "なし";
                }
                else
                {
                    outlaysText.text = "";
                    for (int i = 0; i < declaredProfile.Outlays.Count; i++)
                    {
                        outlaysText.text += declaredProfile.Outlays[i] + "\n";
                    }
                    outlaysText.text = outlaysText.text.TrimEnd('\n'); // 最後の改行を削除
                }
            }
        }
        else
        {
            Debug.LogWarning("TargetData is not assigned.");
        }
    }
}