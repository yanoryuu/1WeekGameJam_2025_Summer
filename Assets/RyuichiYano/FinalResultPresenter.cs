using R3;
using unityroom.Api;

public class FinalResultPresenter
{
    private PlayerModel playerModel;
    
    private FinalResultView finalResultView;
    
    private CompositeDisposable disposable;
    
    private GamePhaseManager gamePhaseManager;
    
    public FinalResultPresenter(PlayerModel playerModel, FinalResultView finalResultView, GamePhaseManager gamePhaseManager)
    {
        this.playerModel = playerModel;
        this.finalResultView = finalResultView;
    }

    public void Initialize()
    {
        disposable.Dispose();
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
                gamePhaseManager.ChangePhase(GamePhaseType.SelectDifficulty);
                
                SoundManager.Instance.PlaySE("PushButton");
                
                //初期化
                playerModel.Initialize();
            })
            .AddTo(disposable);
    }
    
    //ゲームが終わったらここを呼ぶ
    private void FinishFinalResult()
    {
        finalResultView.ShowResult(playerModel.currentMoney.Value);
        UnityroomApiClient.Instance.SendScore(1, playerModel.currentMoney.Value,ScoreboardWriteMode.HighScoreDesc);
    }
}
