using UnityEngine;
using TMPro;
using DG.Tweening;

public class ManualController : MonoBehaviour
{
    public GameObject[] spreads; //見開きページの配列
    public GameObject manual;
    private int currentIndex = 0; //配列のインデックス
    private bool isTurning = false;

    public TextMeshProUGUI leftPageNumberText;
    public TextMeshProUGUI rightPageNumberText;
    public int leftCurrentPage = 1; //左側のページ番号
    public int rightCurrentPage = 2; //右側のページ番号

    private int maxPage; //最大ページ番号

    [Header("Animation Settings")]
    public float turnDuration = 0.5f; //ページめくりにかかる時間

    // パラメータの初期化
    void Start()
    {
        maxPage = spreads.Length * 2;
        ShowSpreadImmediate(0);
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
        SoundManager.Instance?.PlaySE("PushButton");
        if (isTurning || currentIndex >= spreads.Length - 1) return;

        isTurning = true; //ページめくり中のフラグを立てる

        //今表示しているページを閉じるアニメーション
        spreads[currentIndex].transform
        .DORotate(new Vector3(0,90,0),turnDuration)
        .SetEase(Ease.InCubic) //ゆっくり→最後早く
        .OnComplete(() =>
        {

            //今のページを非表示にする
            spreads[currentIndex].SetActive(false);

            //ページ番号を進める
            leftCurrentPage += 2;
            rightCurrentPage += 2;
            currentIndex++;

            ShowSpreadImmediate(currentIndex);
            spreads[currentIndex].transform.localRotation = Quaternion.Euler(0, -90, 0);

            //次のページを「開く」アニメーション
            spreads[currentIndex].transform
            .DORotate(Vector3.zero, turnDuration)
            .SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                //最後に「ページめくり終了」プラグに戻す
                isTurning = false;
            });
        });





    }

    //前へボタンのページの遷移処理
    public void PrevSpread()
    {
        SoundManager.Instance?.PlaySE("PushButton");
        if (isTurning || currentIndex <= 0) return;

        isTurning = true;

        //今のページを閉じる
        spreads[currentIndex].transform
        .DORotate(new Vector3(0,-90,0),turnDuration)
        .SetEase(Ease.InCubic)
        .OnComplete(() =>
        {
            spreads[currentIndex].SetActive(false);

            //ページ番号を戻す
            leftCurrentPage -= 2;
            rightCurrentPage -= 2;
            currentIndex--;

            //前のページ表示
            ShowSpreadImmediate(currentIndex);
            spreads[currentIndex].transform.localRotation = Quaternion.Euler(0, 90, 0);

            //開くアニメーション
            spreads[currentIndex].transform
            .DORotate(Vector3.zero,turnDuration)
            .SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                isTurning = false;
            });
        });



    }

    //即時にページを表示（アニメーションなし）
    public void ShowSpreadImmediate(int index)
    {
        for (int i = 0; i < spreads.Length; i++)
        {
            spreads[i].SetActive(i == index);
            if (i == index)
            {
                spreads[i].transform.localScale = Vector3.one; //正常のサイズに戻す
            }
        }
        UpdatePageNumber();
    }

    //マニュアル表示処理
    public void OpenManual()
    {
        SoundManager.Instance?.PlaySE("PushButton");
        manual.SetActive(true);
    }

    //マニュアル非表示処理
    public void CloseManual()
    {
        SoundManager.Instance?.PlaySE("PushButton");
        manual.SetActive(false);
    }
}
