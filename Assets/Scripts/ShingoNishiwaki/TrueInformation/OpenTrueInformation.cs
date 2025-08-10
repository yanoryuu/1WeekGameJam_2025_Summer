using UnityEngine;


public class OpenTrueInformation : MonoBehaviour
{
    public Toggle[] checkBoxes; //チェックボックスの配列
    public Button checkButton; //調査依頼ボタン

    [Serialize] private PlayingPresenter presenter; //処理するクラスのコンストラクタ

    //チェックボックスを選択し、調査依頼ボタンを押された時の処理
    public void CheckSelection()
    {
        int CheckCount = 0; //チェックボックスの数のカウント
        List<int> selectID = new List<int>();

        for (int i = 0, j = 0; i < checkBoxes.Length; i++, j++)
        {
            if (checkBoxes[i].isOn) //押していたら
            {
                selectID.Add(i); //選択したチェックボックスIDの追加
                checkBoxes[i].SetActive(false); //選択されたチェックボックスを非表示
            }
        }
        presenter.Investigate(selectID); //情報の再表示

    }



}
