using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using System.Linq;
#endif

[CreateAssetMenu(fileName = "Target", menuName = "TaxGame/Target")]
public class TargetData : ScriptableObject
{
    // IDをつけて、ターゲットを識別できるようにする アクセス時の指定に便利
    [SerializeField] private long targetId;

    [SerializeField] private Profile declaredProfile;
    [SerializeField] private Profile actualProfile;

    public long TargetId => targetId;

    public Profile DeclaredProfile => declaredProfile;
    public Profile ActualProfile => actualProfile;

#if UNITY_EDITOR
    // IDを自動で割り振るためのボタンをインスペクターに表示する
    [ContextMenu("Assign New Unique ID")]
    private void AssignNewUniqueID()
    {
        string[] guids = AssetDatabase.FindAssets("t:TargetData");

        // 現在存在するIDの中で、最大のものを探す
        long maxId = 0;
        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<TargetData>(path);
            if (asset.targetId > maxId)
            {
                maxId = asset.targetId;
            }
        }

        // 新しいIDとして、(最大のID + 1) を設定
        this.targetId = maxId + 1;

        // 変更を保存
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();

        Debug.Log($"新しいユニークID '{this.targetId}' を '{this.name}' に割り当てました。", this);
    }

    // 申告情報を実際の情報にコピーするメソッド
    [ContextMenu("Copy Declared Profile to Actual Profile")]
    private void CopyDeclaredProfileToActualProfile()
    {
        if (declaredProfile != null && actualProfile != null)
        {
            actualProfile.CopyFrom(declaredProfile);
            EditorUtility.SetDirty(this);
        }
    }

    /* 内容変更時に要素数の制御メソッドを呼び出す */
    private void OnValidate()
    {
        declaredProfile?.ValidateListCounts();

        actualProfile?.ValidateListCounts();
    }
#endif
}
