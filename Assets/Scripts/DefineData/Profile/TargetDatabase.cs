using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TargetDatabase", menuName = "TaxGame/Database")]
public class TargetDatabase : ScriptableObject
{
    // ここに、全てのTargetDataアセットを格納する
    [SerializeField] private List<TargetData> allTargetData;

    // 外部からリストを読み取り専用でアクセスできるようにする
    public IReadOnlyList<TargetData> AllTargetData => allTargetData;
}