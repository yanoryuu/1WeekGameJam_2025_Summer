using System.Collections.Generic;
using UnityEngine;

public class TargetDataManager : MonoBehaviour
{
    [SerializeField] private TargetDatabase targetDatabase;

    public TargetData GetTargetById(long id)
    {
        foreach (var target in targetDatabase.AllTargetData)
        {
            if (target.TargetId == id)
            {
                return target;
            }
        }
        return null; // IDが見つからない場合はnullを返す
    }

    public IReadOnlyList<TargetData> GetAllTarget()
    {
        return targetDatabase.AllTargetData;
    }
}