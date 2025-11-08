using System.ComponentModel;
using UnityEngine;
using R3;
using System.Collections.Generic;
using System.Linq;
using System;

public class PlayingPresenter : MonoBehaviour
{
    const long AvoidMissBonus = 10; // ミスを避けた場合のボーナス(不正していない人を調査しなかった場合)
    const long MissPenalty = -20; // ミスペナルティ(不正していない人を調査した場合, 不正している人を調査しなかった場合)

    const long InvestigateCost = 1; // 1件あたりの調査コスト
    private PlayingModel model;
    private PlayerModel playerModel; // お金などを管理してるモデル
    private ResultPresenter resultPresenter; // 結果を表示するPresenter
    private GamePhaseManager gamePhaseManager;
    [SerializeField] private PlayingView view;

    [SerializeField] private TargetDataManager targetDataManager;
    [SerializeField] private DifficultySettings difficultySettings;

    public void Initialize(PlayerModel playerModel, ResultPresenter resultPresenter, GamePhaseManager gamePhaseManager)
    {
        model = new PlayingModel(targetDataManager, difficultySettings);
        view.Initialize();

        this.playerModel = playerModel;
        this.resultPresenter = resultPresenter;
        this.gamePhaseManager = gamePhaseManager;

        Bind();
    }

    private void Bind()
    {
        /* PlayerModelに変更する */
        playerModel.currentMoney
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
        SoundManager.Instance?.PlaySE("PushButton");

        bool isLying = IsTargetLying();
        // チェックして嘘をついていた-> 的中 お金get
        if (isLying)
        {
            Debug.Log("Target is lying. You get money!");
            /* model.C~~ コメントアウトする */
            // model.ChangeMoney(model.CalcAdditionalPay());
            // データバグでマイナスになる場合があるので、絶対値を取っておく
            resultPresenter?.FinishResearch(Math.Abs(model.CalcAdditionalPay()), true);
        }
        // not的中 お金を失う
        else
        {
            Debug.Log("Target is not lying. You lose money!");
            resultPresenter?.FinishResearch(MissPenalty, false);
        }
        gamePhaseManager.ChangePhase(GamePhaseType.Result);
    }

    /* 要編集 ResultPresenterに結果を送る */
    public void OnNoCheckButtonClicked()
    {
        SoundManager.Instance?.PlaySE("PushButton");

        bool isLying = IsTargetLying();
        // チェックしなかったけど嘘をついていた-> not的中 お金を失う
        if (isLying)
        {
            // not的中の処理
            Debug.Log("Target is lying. You lose money!");
            resultPresenter?.FinishResearch(MissPenalty, false);
        }
        // 的中 ボーナスget?
        else
        {
            // 的中の処理
            Debug.Log("Target is not lying. You get bonus!");
            /* model.C~~ コメントアウトする */
            // model.ChangeMoney(AvoidMissBonus);
            resultPresenter?.FinishResearch(AvoidMissBonus, true);
        }
        gamePhaseManager.ChangePhase(GamePhaseType.Result);
    }

    /* 難易度を選択せずに開始する処理 */
    public void StartWithDefaultDifficulty()
    {
        // hardで開始
        ChooseDifficulty(Difficulty.Hard);
    }

    /* 難易度を選択したときの処理 */
    public void ChooseDifficulty(Difficulty difficulty)
    {
        // 難易度を指定してラウンドをスタート
        model.StartRound(difficulty);
        // ターン数を更新
        playerModel.currentTurn.Value += 1;
        view.RoundInit(); // ラウンドごとの初期化

        // 表示および更新するフィールドを取得
        List<ProfileFieldType> updateAndShowFields = difficultySettings.GetMappingFor(difficulty).containedFields;

        // 情報を更新
        view.UpdateProfile(model.CurrentTarget.DeclaredProfile, 
            updateAndShowFields,
            new List<ProfileFieldType>(),
            updateAndShowFields); // 初期はハイライトなし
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
        Initialize(null, null); // test用にnullを渡す
        ChooseDifficulty(Difficulty.Hard); // 難易度を選択
        model.ChangeMoney(1000000); // 例としてお金を1000000増やす
        // 例として名前、年齢、性別、フォロワー数を調査
        //Investigate(new List<ProfileFieldType> { ProfileFieldType.Name, ProfileFieldType.Age, ProfileFieldType.Gender, ProfileFieldType.Followers, ProfileFieldType.Posts });
        Debug.Log(model.IsTargetLying());
        Debug.Log("追加で払うべきお金: " + model.CalcAdditionalPay());
    }
    */

    public void Investigate(List<ProfileFieldType> investigateInfos)
    {
        SoundManager.Instance?.PlaySE("PushButton");

        // 引数がnullまたは空の場合は何もしない
        if (investigateInfos == null || investigateInfos.Count == 0) return;

        // investigateInfosに基づいて本当の情報を表示する
        // 異なる情報&調査した情報の場合ハイライトする
        var differentFields = model.CurrentTarget.DeclaredProfile.GetDifferentFields(model.CurrentTarget.ActualProfile);
        var highlightedFields = investigateInfos.Where(info => differentFields.Contains(info)).ToList();

        var showFields = difficultySettings.GetMappingFor(model.CurrentDifficulty).containedFields;

        // 表示更新
        view.UpdateProfile(model.CurrentTarget.ActualProfile, showFields, highlightedFields, investigateInfos);

        // 調査した分だけお金を失う
        /* PlayerModelに変更する */
        playerModel.ChangeMoney(-InvestigateCost * investigateInfos.Count);
    }
}