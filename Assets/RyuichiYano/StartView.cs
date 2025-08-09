using R3;
using UnityEngine;
using UnityEngine.UI;
public class StartView : MonoBehaviour
{
    [SerializeField] private Button gameStartButton;
    [SerializeField] private Button settingButton;
    
    public Subject<Unit> gameStartButtonClicked {get; private set; } = new() ;
    public Subject<Unit> settingButtonClicked { get; private set; } = new();

    public void Awake()
    {
        gameStartButton.onClick.AddListener(() => gameStartButtonClicked.OnNext(Unit.Default));
        settingButton.onClick.AddListener(() => settingButtonClicked.OnNext(Unit.Default));
    }
}
