using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class OpenTrueInformation : MonoBehaviour
{
    public Toggle[] checkBoxes; //チェックボックスの配列
    public Button checkButton; //調査依頼ボタン

    [SerializeField] private PlayingPresenter presenter; //処理するクラスのコンストラクタ

    //チェックボックスを選択し、調査依頼ボタンを押された時の処理
    public void CheckSelection()
    {
        List<int> selectID = new List<int>();

        for (int i = 0; i < checkBoxes.Length; i++)
        {
            if (checkBoxes[i].isOn) //押していたら
            {
                selectID.Add(i); //選択したチェックボックスIDの追加
                checkBoxes[i].gameObject.SetActive(false); //選択されたチェックボックスを非表示
            }
        }
        presenter.Investigate(selectID); //情報の再表示

    }

}
