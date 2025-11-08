using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using R3;

public class ResultView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI resultSuccessText;
    [SerializeField] private Button nextButton;
    [SerializeField] private TextMeshProUGUI currentMoneyText;
    
    public Subject<Unit> nextButtonClicked { get; private set; } = new();

    private void Awake()
    {
        nextButton.onClick.AddListener(() => nextButtonClicked.OnNext(Unit.Default));
    }

    public void showResult(long score,bool isSuccess,long currentMoney)
    {
        moneyText.text = $"得られた金額:{score}万円";

        currentMoneyText.text = $"所持金:{currentMoney.ToString()}万円";
        
        if (isSuccess)
        {
            resultSuccessText.text = "成功!";
        }
        else
        {
            resultSuccessText.text = "失敗";
        }
    }
}
