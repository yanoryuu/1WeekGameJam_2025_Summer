using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using unityroom.Api;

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

    public void ShowResult(int finalMoney)
    {
        moneyText.text = $"最終的に徴収した税金:{finalMoney}";
    }
}
