using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public GameObject panelGameOver;
    public TMP_Text finalScoreText;

    public ScoreManager scoreManager;

    public void ShowGameOver()
    {
        panelGameOver.SetActive(true);

        int finalScore = scoreManager.GetScore();

        finalScoreText.text = "Final Score: " + finalScore;

        Time.timeScale = 0f;
    }
}