using System.ComponentModel;
using UnityEngine;
using R3;
using System.Collections.Generic;

public class PlayingPresenter : MonoBehaviour
{
    const long AvoidMissBonus = 1000000; // ミスを避けた場合のボーナス(不正していない人を調査しなかった場合)
    const long InvestigateCost = 100000; // 1件あたりの調査コスト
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

    /* 要編集 ResultPresenterに結果を送る */
    public void OnCheckButtonClicked()
    {
        bool isLying = IsTargetLying();
        // チェックして嘘をついていた-> 的中 お金get
        if (isLying)
        {
            Debug.Log("Target is lying. You get money!");
            model.ChangeMoney(model.CalcAdditionalPay());
        }
        // not的中 life減る
        else
        {
            Debug.Log("Target is not lying. You lose life!");
        }
    }

    /* 要編集 ResultPresenterに結果を送る */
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
            model.ChangeMoney(AvoidMissBonus);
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
        model.ChangeMoney(1000000); // 例としてお金を1000000増やす
        Investigate(new List<int> { 0, 1, 2, 5 }); // 例として0, 1, 2, 5番の情報を調査
        Debug.Log(model.IsTargetLying());
        Debug.Log("追加で払うべきお金: " + model.CalcAdditionalPay());
    }
    */

    public void Investigate(List<int> investigateIds)
    {
        

        // investigateIdsに基づいて本当の情報を表示する
        view.SetTrueProfile(investigateIds, model.CurrentTarget.ActualProfile);

        // 調査した分だけお金を失う
        model.ChangeMoney(-InvestigateCost * investigateIds.Count);
    }
}