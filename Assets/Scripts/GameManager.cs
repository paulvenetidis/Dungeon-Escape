using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int coinsCollected = 0;
    public int totalCoins = 5;

    public TMP_Text cointText;
    public Animator doorAnimator;

    public PlayerRespawn playerRespawn;
    public EnemyAI enemyAI;

    public GameObject[] coins;

    public GameObject winPanel;

    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        Time.timeScale = 1f;
        UpdateCoinText();
    }

    public void AddCoin()
    {
        coinsCollected++;

        UpdateCoinText();

        Debug.Log("Coins collected: " + coinsCollected);

        if (coinsCollected == totalCoins)
        {
            doorAnimator.SetTrigger("OpenDoor");
        }
    }

    public void ResetRound()
    {
        playerRespawn.Respawn();
        enemyAI.Respawn();

        coinsCollected = 0;
        UpdateCoinText();

        foreach (GameObject coin in coins)
        {
            coin.SetActive(true);
        }

        doorAnimator.ResetTrigger("OpenDoor");
        doorAnimator.Rebind();
        doorAnimator.Update(0f);
    }

    void UpdateCoinText()
    {
        cointText.text = "Keys: " +coinsCollected + " / " + totalCoins;
    }

    public void WinGame()
    {
        winPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}

