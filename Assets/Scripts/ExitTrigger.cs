using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
   private GameManager gameManager;
    
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameManager.WinGame();
        }
    }

    
}
