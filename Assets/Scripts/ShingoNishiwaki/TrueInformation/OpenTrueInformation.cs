using UnityEngine;


public class OpenTrueInformation : MonoBehaviour
{
    public Toggle[] checkBoxes; //チェックボックスの配列
    public Button checkButton; //調査依頼ボタン

    [Serialize] private PlayingPresenter presenter; //処理するクラスのコンストラクタ

    public void CheckSelection()
    {
        int CheckCount = 0; //チェックボックスの数のカウント
        // List<int> selectID = new List<int>();

        for (int i = 0, j = 0; i < checkBoxes.Length; i++, j++)
        {
            if (checkBoxes[i].isOn) //押していたら
            {
                CheckCount++;
                //リストにidを追加
                //選択したチェックボックスの数に応じてお金を引く処理(引数 チェックボックスの数)

            }
        }
        // presenter.Investigate(selectID);
    }



}
