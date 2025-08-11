using System.Collections.Generic;
using R3;

public class PlayingModel
{
    // 今調査している対象の情報
    private TargetData currentTarget;
    public TargetData CurrentTarget => currentTarget;

    // すでに調査した対象のIDリスト
    private HashSet<long> investigatedTargetIds;
    public IReadOnlyCollection<long> InvestigatedTargetIds => investigatedTargetIds;

    private readonly ReactiveProperty<long> getMoney;
    public ReadOnlyReactiveProperty<long> GetMoney => getMoney;

    public PlayingModel()
    {
        // 初期化処理
        currentTarget = null;
        investigatedTargetIds = new HashSet<long>();
        getMoney = new ReactiveProperty<long>(0);
    }

    public void SetCurrentTarget(TargetData target)
    {
        currentTarget = target;
        if (target != null)
        {
            investigatedTargetIds.Add(target.TargetId);
        }
    }

    public void ChangeMoney(long amount)
    {
        getMoney.Value += amount;
    }

    public void ResetModel()
    {
        currentTarget = null;
        investigatedTargetIds.Clear();
        getMoney.Value = 0;
    }

    /* 調査対象が嘘をついているかどうかを判断する */
    /* プレイヤーが真の情報を得ているかどうかは関係ない */
    public bool IsTargetLying()
    {
        // 申告情報と実際の情報を比較して、嘘をついているかどうかを判断
        var declaredProfile = currentTarget.DeclaredProfile;
        var actualProfile = currentTarget.ActualProfile;

        // 同じなら嘘をついていない 異なるなら嘘をついている
        return !declaredProfile.IsSame(actualProfile);
    }

    /* ターゲットが払った金額と実際に払うべき金額を計算する */
    public double CalcDiffMoney()
    {
        // double paidAmount =
        // double requiredAmount = currentTarget.GetRequiredMoney();

        // return paidAmount - requiredAmount;
        return 0;
    }

    private double calcNeedMoney(Profile profile)
    {
        // //double baseAmount = profile.GetBaseAmount();
        // double bonusAmount = profile.GetBonusAmount();
        // return baseAmount + bonusAmount;
        return 0;
    }
}
