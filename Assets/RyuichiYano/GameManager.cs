using R3;
using UnityEngine;

//ゲームマネージャー
public class GameManager : MonoBehaviour
{
    // Manager
    private GamePhaseManager gamePhaseManager;

    // Presenter
    private StartPresenter startPresenter;
    private ResultPresenter resultPresenter;
    private FinalResultPresenter finalResultPresenter;
    private SelectDifficultyPresenter selectDifficultyPresenter;
    private SettingPresenter settingPresenter;
    [SerializeField] private PlayingPresenter playingPresenter;
    
    //Model
    private StartModel startModel;
    private PlayerModel playerModel;
    
    //View
    [SerializeField] private StartView startView;
    [SerializeField] private GamePanelManager gamePanelManager;
    [SerializeField] private ResultView resultView;
    [SerializeField] private FinalResultView finalResultView;
    [SerializeField] private SelectDifficultyView selectDifficultyView;
    [SerializeField] private SettingView settingView;
    public void Awake()
    {
        startModel = new StartModel();

        playerModel = new PlayerModel();

        gamePhaseManager = new GamePhaseManager(GamePhaseType.Start, gamePanelManager);
        
        gamePhaseManager.Initialize();
        
        startPresenter = new StartPresenter(startModel,startView,gamePhaseManager, playingPresenter);
        
        startPresenter.Initialize();

        finalResultPresenter = new FinalResultPresenter(playerModel, finalResultView, gamePhaseManager, playingPresenter);

        finalResultPresenter.Initialize();
        
        resultPresenter = new ResultPresenter(resultView, playerModel, gamePhaseManager, playingPresenter, finalResultPresenter);

        resultPresenter.Initialize();
        
        selectDifficultyPresenter = new SelectDifficultyPresenter(selectDifficultyView, playerModel);

        selectDifficultyPresenter.Initialize();

        settingPresenter = new SettingPresenter(settingView, gamePhaseManager);

        settingPresenter.Initialize();

        playingPresenter.Initialize(playerModel, resultPresenter, gamePhaseManager);
    }
}
