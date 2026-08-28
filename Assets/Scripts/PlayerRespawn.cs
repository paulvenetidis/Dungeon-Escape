using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform spawnPoint;
    public float lethalFallDistance = 1.6f;

    private CharacterController controller;

    private float fallStartY;
    private bool wasGrounded;

    private GameManager gameManager;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        wasGrounded = controller.isGrounded;
        fallStartY = transform.position.y;

        gameManager = FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        bool isGrounded = controller.isGrounded;

        //When the player leaves ground
        if (wasGrounded && !isGrounded)
        {
            fallStartY = transform.position.y;
        }

        //Player landed
        if (!wasGrounded && isGrounded)
        {
            float fallDistance = fallStartY - transform.position.y;

            Debug.Log("Fall distance: " + fallDistance);

            if (fallDistance >+lethalFallDistance)
            {
                gameManager.ResetRound();
            }
        }

        wasGrounded = isGrounded;
    }

    public void Respawn()
    {
        controller.enabled = false;

        transform.position = spawnPoint.position;

        controller.enabled = true;
    }
}
