using UnityEngine;

public class PlayerFinish : MonoBehaviour
{
    public GameObject FinishUI;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Finish"))
        {
            FinishUI.SetActive(true);
            GetComponent<PlayerScript>().enabled = false;
            Time.timeScale = 0f; 
        }
    }
}