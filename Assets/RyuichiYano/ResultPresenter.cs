using R3;

public class ResultPresenter
{
    private ResultView resultView;
    private PlayerModel playerModel;
    private CompositeDisposable disposable;
    private GamePhaseManager gamePhaseManager;

    public ResultPresenter(ResultView resultView, PlayerModel playerModel, GamePhaseManager gamePhaseManager)
    {
        this.resultView = resultView;
        this.playerModel = playerModel;
    }
    
    public void Initialize()
    {
        disposable?.Dispose();
        disposable  = new CompositeDisposable();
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
                gamePhaseManager.ChangePhase(GamePhaseType.SelectDifficulty);
                SoundManager.Instance.PlaySE("PushButton");
            })
            .AddTo(disposable);
    }
}
