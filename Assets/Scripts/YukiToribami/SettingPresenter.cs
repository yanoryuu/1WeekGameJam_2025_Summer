using R3;
using UnityEngine;

public class SettingPresenter
{
    private CompositeDisposable disposable;
    private SettingView settingView;
    private GamePhaseManager gamePhaseManager;

    public SettingPresenter(SettingView settingView, GamePhaseManager gamePhaseManager)
    {
        this.settingView = settingView;
        this.gamePhaseManager = gamePhaseManager;
    }

    public void Initialize()
    {
        disposable?.Dispose();
        disposable = new CompositeDisposable();
        Bind();
    }

    private void Bind()
    {
        settingView.backButtonClicked.Subscribe(_ =>
        {
            SoundManager.Instance.PlaySE("PushButton");
            gamePhaseManager.ChangePhase(GamePhaseType.Start);
        }).AddTo(disposable);
    }
}
