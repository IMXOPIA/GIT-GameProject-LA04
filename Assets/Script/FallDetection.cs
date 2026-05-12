using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public float fallLimit = -10f;
    public GameObject gameOverPanel;

    bool isDead = false;

    void Update()
    {
        if (isDead) return;

        if (transform.position.y < fallLimit)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        gameOverPanel.SetActive(true); // munculin panel
        Time.timeScale = 0f;           // pause game
    }
}