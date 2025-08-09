using UnityEngine;

public class TargetDataManager : MonoBehaviour
{
    [SerializeField] private TargetDatabase targetDatabase;

    public TargetData GetTargetById(int id)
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
}