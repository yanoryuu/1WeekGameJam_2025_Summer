using UnityEngine;
using TMPro;

public class ManualController : MonoBehaviour
{
    public GameObject[] spreads; //見開きページの配列
    public GameObject manual;
    private int currentIndex = 0; //配列のインデックス

    public TextMeshProUGUI leftPageNumberText;
    public TextMeshProUGUI rightPageNumberText;
    public int leftCurrentPage = 1; //左側のページ番号
    public int rightCurrentPage = 2; //右側のページ番号

    private int maxPage; //最大ページ番号

    // パラメータの初期化
    void Start()
    {
        maxPage = spreads.Length * 2;
        ShowSpread(0);
    }

    //ページ番号の表示
    public void UpdatePageNumber()
    {
        leftPageNumberText.text = leftCurrentPage + "/" + maxPage;
        rightPageNumberText.text = rightCurrentPage + "/" + maxPage;
    }



    //次へボタンのページの遷移処理
    public void NextSpread()
    {
        if (currentIndex < spreads.Length - 1)
        {
            leftCurrentPage += 2;
            rightCurrentPage += 2;
            currentIndex++;
            ShowSpread(currentIndex);
        }
    }

    //前へボタンのページの遷移処理
    public void PrevSpread()
    {
        if (currentIndex > 0)
        {
            leftCurrentPage -= 2;
            rightCurrentPage -= 2;
            currentIndex--;
            ShowSpread(currentIndex);
        }
    }

    //ページ遷移処理
    public void ShowSpread(int index)
    {
        for (int i = 0; i < spreads.Length; i++)
        {
            spreads[i].SetActive(i == index);
        }
        UpdatePageNumber();
    }

    //マニュアル表示処理
    public void OpenManual()
    {
        manual.SetActive(true);
    }

    //マニュアル非表示処理
    public void CloseManual()
    {
        manual.SetActive(false);
    }
}
