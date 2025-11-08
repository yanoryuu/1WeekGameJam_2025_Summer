using R3;
using UnityEngine;

public class SelectDifficultyPresenter
{
    
    private SelectDifficultyView selectDifficultyView;
    private PlayerModel playerModel;
    
    private CompositeDisposable disposable;
    
    public SelectDifficultyPresenter(SelectDifficultyView selectDifficultyView,PlayerModel playerModel)
    {
        this.selectDifficultyView = selectDifficultyView;
        this.playerModel = playerModel;
    }
    
    public void Initialize()
    {
        disposable?.Dispose();
        disposable  = new CompositeDisposable();
        
        Bind();
    }
    
    public void Bind()
    {
        selectDifficultyView.easyButtonClicked.Subscribe(_ =>
        {
            SoundManager.Instance.PlaySE("PushButton");
        }).AddTo(disposable);

        selectDifficultyView.normalButtonClicked.Subscribe(_ =>
        {
            SoundManager.Instance.PlaySE("PushButton");
        }).AddTo(disposable);

        selectDifficultyView.hardButtonClicked.Subscribe(_ =>
        {
            SoundManager.Instance.PlaySE("PushButton");
        }).AddTo(disposable);

    }
}
