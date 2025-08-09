using R3;

public class StartPresenter
{
    private StartModel startModel;
    
    private StartView startView;
    
    private GamePhaseManager gamePhaseManager;
    
    private CompositeDisposable disposable;
    public StartPresenter(StartModel  startModel, StartView startView, GamePhaseManager gamePhaseManager)
    {
        this.startModel = startModel;
        this.startView = startView;
        this.gamePhaseManager = gamePhaseManager;
    }

    //初期化
    public void Initialize()
    {
        disposable = new CompositeDisposable();
        
        Bind();
    }

    //バインド
    private void Bind()
    {
        startView.gameStartButtonClicked.Subscribe(_ => gamePhaseManager.ChangePhase(GamePhaseType.Playing))
            .AddTo(disposable);
        
        startView.settingButtonClicked.Subscribe(_ => gamePhaseManager.ChangePhase(GamePhaseType.Setting))
            .AddTo(disposable);
    }
}
