using System.ComponentModel;
using UnityEngine;
using R3;
using System.Collections.Generic;

public class PlayingPresenter : MonoBehaviour
{
    const long InvestigateCost = 10;
    private PlayingModel model;
    [SerializeField] private PlayingView view;

    [SerializeField] private TargetDataManager targetDataManager;

    public void Initialize()
    {
        model = new PlayingModel();
        view.Initialize();

        Bind();
    }

    private void Bind()
    {
        model.GetMoney
            .Subscribe(view.UpdateMoneyDisplay)
            .AddTo(this);

        view.CheckButton.OnClickAsObservable()
            .Subscribe(_ => OnCheckButtonClicked())
            .AddTo(this);

        view.NoCheckButton.OnClickAsObservable()
            .Subscribe(_ => OnNoCheckButtonClicked())
            .AddTo(this);
    }

    public void OnCheckButtonClicked()
    {
        bool isLying = IsTargetLying();
        // チェックして嘘をついていた-> 的中 お金get
        if (isLying)
        {
            Debug.Log("Target is lying. You get money!");
            // お金を得る処理
        }
        // not的中 life減る
        else
        {
            Debug.Log("Target is not lying. You lose life!");
        }
    }

    public void OnNoCheckButtonClicked()
    {
        bool isLying = IsTargetLying();
        // チェックしなかったけど嘘をついていた-> not的中 life減る
        if (isLying)
        {
            // not的中の処理
            Debug.Log("Target is lying. You lose life!");
        }
        // 的中 ボーナスget?
        else
        {
            // 的中の処理
            Debug.Log("Target is not lying. You get bonus!");
        }
    }

    /* ターゲットを選択したときの処理 */
    public void ChooseTarget(int targetId)
    {
        TargetData target = targetDataManager.GetTargetById(targetId);
        model.SetCurrentTarget(target);

        if (target != null)
        {
            view.SetDeclaredProfile(target.DeclaredProfile);
        }
    }

    /* 調査対象が嘘をついているかどうかを判断する */
    private bool IsTargetLying()
    {
        return model.IsTargetLying();
    }

    /* テスト用 */
    /*
    public void Start()
    {
        Test();
    }

    private void Test()
    {
        Initialize();
        ChooseTarget(2); // 例
        model.ChangeMoney(1000); // 例としてお金を1000増やす
        view.SetTrueProfile(new List<int> { 0, 1, 2 }, model.CurrentTarget.ActualProfile);
        Debug.Log(model.IsTargetLying());
    }
    */

    public void Investigate(List<int> investigateIds)
    {
        // investigateIdsに基づいて本当の情報を表示する
        view.SetTrueProfile(investigateIds, model.CurrentTarget.ActualProfile);

        // 調査した分だけお金を失う
        model.ChangeMoney(-InvestigateCost);
    }
}