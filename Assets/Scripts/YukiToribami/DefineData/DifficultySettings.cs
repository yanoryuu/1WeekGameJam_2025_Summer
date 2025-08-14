using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "DifficultySettings", menuName = "TaxGame/Difficulty Settings")]
public class DifficultySettings : ScriptableObject
{
    // 難易度ごとの設定リスト
    [SerializeField] private List<DifficultyInfoMapping> mappings;
    
    // 指定された難易度の設定情報を返す
    public DifficultyInfoMapping GetMappingFor(Difficulty difficulty)
    {
        return mappings.FirstOrDefault(m => m.DifficultyLevel == difficulty);
    }
}

// 難易度と、表示する情報のリストを紐付けるための構造体
[System.Serializable]
public struct DifficultyInfoMapping
{
    public Difficulty DifficultyLevel;
    
    // この難易度で表示する情報のリスト
    public List<ProfileFieldType> VisibleFields;
}