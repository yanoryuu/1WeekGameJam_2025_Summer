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
        currentMoneyText.text = $"所持金:{currentMoney.ToString()}万円";
        
        if (isSuccess)
        {
            moneyText.text = $"得られた金額:{score}万円";
            resultSuccessText.text = "成功!";
        }
        else
        {
            moneyText.text = $"失った金額:{Math.Abs(score)}万円";
            resultSuccessText.text = "失敗";
        }
    }
}
