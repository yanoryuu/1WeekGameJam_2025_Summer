using R3;

public class GamePhaseManager
{
    private GamePanelManager gamePanelManager;
    public ReactiveProperty<GamePhaseType>  currentGamePhase { get; private set; } = new ReactiveProperty<GamePhaseType>();
    private CompositeDisposable disposable;

    public GamePhaseManager(GamePhaseType phaseType, GamePanelManager gamePanelManager)
    {
        currentGamePhase.Value = phaseType;
        this.gamePanelManager = gamePanelManager;
    }

    public void Initialize()
    {
        disposable = new CompositeDisposable();
        
        Bind();
    }

    private void Bind()
    {
        currentGamePhase.Subscribe(x =>
            {
                gamePanelManager.OnPhaseChanged(x);
            })
            .AddTo(disposable);
    }

    public void ChangePhase(GamePhaseType phaseType)
    {
        currentGamePhase.Value = phaseType;
    }
}
