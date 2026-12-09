
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("References")]
    public Transform respawnPoint;
    public CheckpointFeedback checkpointFeedback;

    [Header("Runtime Status")]
    public bool isActivated;

    void Awake()
    {
        isActivated = false;

        // Tu dong tim CheckpointFeedback
        if (checkpointFeedback == null)
        {
            checkpointFeedback =
                GetComponent<CheckpointFeedback>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        // Kiem tra Player
        if (playerHealth == null ||
            playerHealth.isDead)
        {
            return;
        }

        // Xac dinh vi tri hoi sinh
        Vector3 position =
            respawnPoint != null
            ? respawnPoint.position
            : transform.position;

        // Luu vi tri hoi sinh
        playerHealth.SetCheckpoint(position);

        // Chi kich hoat hieu ung mot lan
        if (!isActivated)
        {
            isActivated = true;

            if (checkpointFeedback != null)
            {
                checkpointFeedback.ActivateCheckpoint();
            }
            else
            {
                Debug.LogWarning(
                    "CheckpointFeedback is missing!"
                );
            }

            Debug.Log("CHECKPOINT ACTIVATED!");
        }
    }
}
