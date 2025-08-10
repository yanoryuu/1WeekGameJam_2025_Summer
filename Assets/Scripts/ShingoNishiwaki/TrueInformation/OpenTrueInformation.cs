using UnityEngine;


public class OpenTrueInformation : MonoBehaviour
{
    public Toggle[] checkBoxes; //チェックボックスの配列
    public Button checkButton; //摘発ボタン

    //PlayingPresenter コンストラクタ化

    public void CheckSelection()
    {
        int CheckCount = 0; //チェックボックスの数のカウント
        for (int i = 0; i < checkBoxes.Length; i++)
        {
            if (checkBoxes[i].isOn) //押していたら
            {
                CheckCount++;
                //再表示を呼び出す処理（引数 id）
                //選択したチェックボックスの数に応じてお金を引く処理(引数 チェックボックスの数)

            }
        }
    }



}
