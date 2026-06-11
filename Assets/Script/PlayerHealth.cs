using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public TMP_Text healthText;

    public GameObject gameOverPanel;

    void Start()
    {
        currentHealth = maxHealth;
        healthText.color = Color.red;
        UpdateHealthUI();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        healthText.text = "Health: " + currentHealth;
    }

    void Die()
    {
        gameOverPanel.SetActive(true);
        GetComponent<PlayerScript>().enabled = false;
        Time.timeScale = 0f;
    }
}