using R3;

public class ResultPresenter
{
    private ResultView resultView;
    private PlayerModel playerModel;
    private CompositeDisposable disposable;
    private GamePhaseManager gamePhaseManager;
    private PlayingPresenter playingPresenter;
    private FinalResultPresenter finalResultPresenter;

    public ResultPresenter(ResultView resultView, PlayerModel playerModel, GamePhaseManager gamePhaseManager,
    PlayingPresenter playingPresenter, FinalResultPresenter finalResultPresenter)
    {
        this.resultView = resultView;
        this.playerModel = playerModel;
        this.gamePhaseManager = gamePhaseManager;
        this.playingPresenter = playingPresenter;
        this.finalResultPresenter = finalResultPresenter;
    }
    
    public void Initialize()
    {
        disposable?.Dispose();
        disposable = new CompositeDisposable();
        Bind();
    }

    public void FinishResearch(long score, bool isSuccess)
    {
        var currentMoney = playerModel.ChangeMoney(score);
        resultView.showResult(score, isSuccess, currentMoney);
    }
    public void Bind()
    {
        resultView.nextButtonClicked.Subscribe(x =>
            {
                if(playerModel.currentTurn.Value > PlayerInitParameter.MaxTurn - 1)
                {
                    finalResultPresenter.FinishFinalResult();
                    gamePhaseManager.ChangePhase(GamePhaseType.FinalResult);
                }
                else
                {
                    playingPresenter.StartWithDefaultDifficulty();
                    gamePhaseManager.ChangePhase(GamePhaseType.Playing);
                }
                SoundManager.Instance.PlaySE("PushButton");
            })
            .AddTo(disposable);
    }
}
