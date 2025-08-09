using UnityEngine;

public class ManualController : MonoBehaviour
{
    public GameObject[] spreads; //見開きページの配列
    public GameObject manual;
    private int currentIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowSpread(0);
    }

    public void NextSpread()
    {
        if (currentIndex < spreads.Length - 1)
        {
            currentIndex++;
            ShowSpread(currentIndex);
        }
    }

    public void PrevSpread()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            ShowSpread(currentIndex);
        }
    }

    public void ShowSpread(int index)
    {
        for (int i = 0; i < spreads.Length; i++)
        {
            spreads[i].SetActive(i == index);
        }
    }

    public void CloseManual()
    {
        manual.SetActive(false);
    }
}
