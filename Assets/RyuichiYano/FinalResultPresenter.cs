using R3;
using unityroom.Api;

public class FinalResultPresenter
{
    private PlayerModel playerModel;
    
    private FinalResultView finalResultView;
    
    private CompositeDisposable disposable;

    private GamePhaseManager gamePhaseManager;
    
    private PlayingPresenter playingPresenter;
    
    public FinalResultPresenter(PlayerModel playerModel, FinalResultView finalResultView, GamePhaseManager gamePhaseManager, PlayingPresenter playingPresenter)
    {
        this.playerModel = playerModel;
        this.finalResultView = finalResultView;
        this.gamePhaseManager = gamePhaseManager;
        this.playingPresenter = playingPresenter;
    }

    public void Initialize()
    {
        disposable?.Dispose();
        disposable = new CompositeDisposable();
        Bind();
    }

    private void Bind()
    {
        finalResultView.goTotitleButtonClicked.Subscribe(_ =>
            {
                gamePhaseManager.ChangePhase(GamePhaseType.Start);
                SoundManager.Instance.PlaySE("PushButton");
                //初期化
                playerModel.Initialize();
            })
            .AddTo(disposable);
        
        finalResultView.RetryButtonClicked.Subscribe(_ =>
            {
                SoundManager.Instance.PlaySE("PushButton");
                //初期化
                playerModel.Initialize();
                // ゲーム開始
                playingPresenter.StartWithDefaultDifficulty();
                gamePhaseManager.ChangePhase(GamePhaseType.Playing);
            })
            .AddTo(disposable);
    }
    
    public void FinishFinalResult()
    {
        long score = playerModel.currentMoney.Value - PlayerInitParameter.InitMoney;// 差額をスコアとする
        finalResultView.ShowResult(score);
        UnityroomApiClient.Instance.SendScore(1, score,ScoreboardWriteMode.HighScoreDesc);
    }
}
