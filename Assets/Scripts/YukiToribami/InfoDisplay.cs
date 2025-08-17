using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InfoDisplay : MonoBehaviour
{
    [SerializeField] private ProfileFieldType fieldType; // 自分がどの情報を担当しているか
    [SerializeField] private TMP_Text valueText; // 値を表示するText
    [SerializeField] private Toggle checkBox; // チェックボックス（調査依頼用）

    public ProfileFieldType FieldType => fieldType;
    public Toggle CheckBox => checkBox;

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

    public void HideCheckBox()
    {
        checkBox.gameObject.SetActive(false);
    }

    public void ShowCheckBox()
    {
        checkBox.gameObject.SetActive(true);
    }
}