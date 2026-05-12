using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text coinText;
    private int coinCount = -100;

    public void AddCoin()
    {
        coinCount += 100;
        coinText.text = "Coins: " + coinCount.ToString();
    }
    public int GetScore()
    {
        return coinCount;
    }
}