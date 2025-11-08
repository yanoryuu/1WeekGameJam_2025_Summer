using R3;

public class StartPresenter
{
    private StartModel startModel;
    
    private StartView startView;

    private GamePhaseManager gamePhaseManager;
    
    private PlayingPresenter playingPresenter;
    
    private CompositeDisposable disposable;
    public StartPresenter(StartModel  startModel, StartView startView, GamePhaseManager gamePhaseManager, PlayingPresenter playingPresenter)
    {
        this.startModel = startModel;
        this.startView = startView;
        this.gamePhaseManager = gamePhaseManager;
        this.playingPresenter = playingPresenter;
    }

    //初期化
    public void Initialize()
    {
        disposable = new CompositeDisposable();

        Bind();
        
        SoundManager.Instance.PlayBGM("DefaultBGM");
    }

    //バインド
    private void Bind()
    {
        startView.gameStartButtonClicked.Subscribe(_ =>
            {
                SoundManager.Instance.PlaySE("PushButton");
                playingPresenter.StartWithDefaultDifficulty(); // デフォルト難易度で開始
                gamePhaseManager.ChangePhase(GamePhaseType.Playing);
            })
            .AddTo(disposable);
        
        startView.settingButtonClicked.Subscribe(_ =>
            {
                SoundManager.Instance.PlaySE("PushButton");
                gamePhaseManager.ChangePhase(GamePhaseType.Setting);
            })
            .AddTo(disposable);
    }
}
