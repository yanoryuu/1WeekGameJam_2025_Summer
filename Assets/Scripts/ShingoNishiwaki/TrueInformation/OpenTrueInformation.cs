using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class OpenTrueInformation : MonoBehaviour
{
    public GameObject[] checkBoxes; //チェックボックスの配列
    public Button InvestigateButton; //調査依頼ボタン



    [SerializeField] private PlayingPresenter presenter; //処理するクラスのコンストラクタ


    public void OnCheckButton()
    {
        CheckSelection();
    }

    //チェックボックスを選択し、調査依頼ボタンを押された時の処理
    public void CheckSelection()
    {
        //送信用リスト
        List<ProfileFieldType> fieldTypeList = new List<ProfileFieldType>();

        foreach (GameObject obj in checkBoxes)
        {
            //InfoDisplayコンポーネントを取得
            InfoDisplay infoDisplay = obj.GetComponent<InfoDisplay>();
            if (infoDisplay == null) continue;

            //Toggleの状態を確認
            Toggle toggle = infoDisplay.CheckBox;
            if (toggle != null && toggle.isOn)
            {
                fieldTypeList.Add(infoDisplay.FieldType); //選択されたFieldTypeを追加
                infoDisplay.HideCheckBox();
            }

        }

        presenter.Investigate(fieldTypeList); //情報の再表示

    }

}
