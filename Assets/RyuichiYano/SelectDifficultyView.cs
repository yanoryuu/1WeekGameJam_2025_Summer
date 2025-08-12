using UnityEngine;
using UnityEngine.UI;
using R3;

public class SelectDifficultyView : MonoBehaviour
{
    [SerializeField] private Button easyButton;
    [SerializeField] private Button normalButton;
    [SerializeField] private Button hardButton;
    
    public Subject<Unit> easyButtonClicked { get; private set; } = new();
    public Subject<Unit> normalButtonClicked { get; private set; } = new();
    public Subject<Unit> hardButtonClicked { get; private set; } = new();
}
