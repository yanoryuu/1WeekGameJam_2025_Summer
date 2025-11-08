using UnityEngine;
using UnityEngine.UI;
using R3;

public class SettingView : MonoBehaviour
{
    [SerializeField] private Button backButton;

    public Subject<Unit> backButtonClicked { get; private set; } = new();

    private void Awake()
    {
        backButton.onClick.AddListener(() => backButtonClicked.OnNext(Unit.Default));
    }
}
