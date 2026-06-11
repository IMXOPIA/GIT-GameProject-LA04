using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI_Retry : MonoBehaviour
{
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}