using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FinalResultView : MonoBehaviour
{
    [SerializeField] private Button goTotitleButton;
    [SerializeField] private Button RetryButton;

    [SerializeField] private TextMeshProUGUI moneyText;

    public Subject<Unit> goTotitleButtonClicked { get; private set; } = new();
    public Subject<Unit> RetryButtonClicked { get; private set; } = new();

    private void Awake()
    {
        goTotitleButton.onClick.AddListener(() => goTotitleButtonClicked.OnNext(Unit.Default));
        RetryButton.onClick.AddListener(() => RetryButtonClicked.OnNext(Unit.Default));
    }

    public void ShowResult(long finalMoney)
    {
        // まず初期値をセット
        moneyText.text = "最終的に徴収した税金:0万円";

        // 0 → finalMoney に1秒かけて変化させる
        DOVirtual.Float(0, finalMoney, 1f, value =>
        {
            moneyText.text = $"最終的に徴収した税金:{value:F0}万円";
        });
    }
}