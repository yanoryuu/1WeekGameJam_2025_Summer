using UnityEngine;
using TMPro;

public class InfoDisplay : MonoBehaviour
{
    // 自分がどの情報を担当しているか
    [SerializeField] private ProfileFieldType fieldType;
    [SerializeField] private TMP_Text baseText; // ラベルを表示するText
    [SerializeField] private TMP_Text valueText; // 値を表示するText

    public ProfileFieldType FieldType => fieldType;

    public void SetText(string text)
    {
        valueText.text = text;
    }

    public void SetColor(Color color)
    {
        valueText.color = color;
    }

    public void SetActive(bool isActive)
    {
        gameObject.SetActive(isActive);
    }
}