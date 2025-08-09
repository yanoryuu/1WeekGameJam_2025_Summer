using R3;
using UnityEngine;

//ゲームマネージャー
public class GameManager : MonoBehaviour
{
    // Manager
    private GamePhaseManager gamePhaseManager;
    
    // Presenter
    private StartPresenter startPresenter;
    
    //Model
    private StartModel startModel;
    
    //View
    [SerializeField] private StartView startView;
    [SerializeField] private GamePanelManager gamePanelManager;
    public void Awake()
    {
        startModel = new StartModel();

        gamePhaseManager = new GamePhaseManager(GamePhaseType.Start, gamePanelManager);
        
        startPresenter = new StartPresenter(startModel,startView,gamePhaseManager);
        
        startPresenter.Initialize();
        
        gamePhaseManager.Initialize();
    }
}
