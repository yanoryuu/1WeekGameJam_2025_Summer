using UnityEngine;

//パネル切り替え用クラス。
public class GamePanelManager : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject settingPanel;
    public GameObject selectDifficultyPanel;
    public GameObject playingPanel;
    public GameObject resultPanel;
    public GameObject finalResultPanel;

    public void OnPhaseChanged(GamePhaseType gamePhase)
    {
        switch (gamePhase)
        {
            case GamePhaseType.Start:
                startPanel.SetActive(true);
                settingPanel.SetActive(false);
                selectDifficultyPanel.SetActive(false);
                playingPanel.SetActive(false);
                resultPanel.SetActive(false);
                finalResultPanel.SetActive(false);
                break;
            
            case GamePhaseType.Setting:
                startPanel.SetActive(false);
                settingPanel.SetActive(true);
                selectDifficultyPanel.SetActive(false);
                playingPanel.SetActive(false);
                resultPanel.SetActive(false);
                finalResultPanel.SetActive(false);
                break;
            
            case GamePhaseType.SelectDifficulty:
                startPanel.SetActive(false);
                settingPanel.SetActive(false);
                selectDifficultyPanel.SetActive(true);
                playingPanel.SetActive(false);
                resultPanel.SetActive(false);
                finalResultPanel.SetActive(false);
                break;
            
            case GamePhaseType.Playing:
                startPanel.SetActive(false);
                settingPanel.SetActive(false);
                selectDifficultyPanel.SetActive(false);
                playingPanel.SetActive(true);
                resultPanel.SetActive(false);
                finalResultPanel.SetActive(false);
                break;
            
            case GamePhaseType.Result:
                startPanel.SetActive(false);
                settingPanel.SetActive(false);
                selectDifficultyPanel.SetActive(false);
                playingPanel.SetActive(false);
                resultPanel.SetActive(true);
                finalResultPanel.SetActive(false);
                break;
            
            case GamePhaseType.FinalResult:
                startPanel.SetActive(false);
                settingPanel.SetActive(false);
                selectDifficultyPanel.SetActive(false);
                playingPanel.SetActive(false);
                resultPanel.SetActive(false);
                finalResultPanel.SetActive(true);
                break;
        }
    }
}
