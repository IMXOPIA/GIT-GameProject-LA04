// Rename or remove this duplicate class definition to resolve CS0101.
// For example, if you have another GameOverUI class elsewhere, you can rename this one:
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