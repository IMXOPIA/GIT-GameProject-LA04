using UnityEngine;

public class Coin : MonoBehaviour
{
    AudioManager audioManager;
    private void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }
        else
        {
            Debug.LogError("No GameObject with tag 'Audio' found in the scene.");
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
            FindAnyObjectByType<ScoreManager>().AddCoin();
            Destroy(gameObject);
    }
}