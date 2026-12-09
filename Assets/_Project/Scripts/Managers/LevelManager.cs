
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LevelManager : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public VictoryUI victoryUI;
    public GameObject healthPanel;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip victorySound;

    [Range(0f, 1f)]
    public float victoryVolume = 0.8f;

    [Header("Runtime Status")]
    public bool isLevelCompleted;
    public float elapsedTime;

    void Awake()
    {
        Time.timeScale = 1f;

        isLevelCompleted = false;
        elapsedTime = 0f;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.ignoreListenerPause = true;
    }

    void Start()
    {
        if (playerHealth == null)
            playerHealth =
                FindAnyObjectByType<PlayerHealth>();

        if (victoryUI != null)
            victoryUI.Hide();
    }

    void Update()
    {
        if (!isLevelCompleted)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    public void CompleteLevel()
    {
        if (isLevelCompleted)
            return;

        if (playerHealth == null ||
            playerHealth.isDead)
            return;

        if (victoryUI == null)
        {
            Debug.LogError("Victory UI is missing!");
            return;
        }

        isLevelCompleted = true;

        // Lay che do choi hien tai.
        string modeName =
            GameModeManager.IsVoiceMode
            ? "VOICE"
            : "KEYBOARD";

        // Khoa dieu khien.
        DisablePlayerControls();

        // An thanh mau.
        if (healthPanel != null)
            healthPanel.SetActive(false);

        // Dong bang gameplay.
        Time.timeScale = 0f;

        // Phat am thanh chien thang.
        if (victorySound != null)
        {
            audioSource.PlayOneShot(
                victorySound,
                victoryVolume
            );
        }

        // Hien thi ket qua.
        victoryUI.Show(elapsedTime, modeName);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log(
            "LEVEL COMPLETED! Time: " +
            elapsedTime.ToString("F2") +
            " | Mode: " + modeName
        );
    }

    private void DisablePlayerControls()
    {
        if (playerHealth == null)
            return;

        if (playerHealth.playerMovement != null)
            playerHealth.playerMovement.enabled = false;

        if (playerHealth.playerAttack != null)
            playerHealth.playerAttack.enabled = false;

        if (playerHealth.playerBreath != null)
            playerHealth.playerBreath.enabled = false;

        if (playerHealth.playerClap != null)
            playerHealth.playerClap.enabled = false;

        if (playerHealth.playerEcho != null)
            playerHealth.playerEcho.enabled = false;

        Rigidbody2D rb =
            playerHealth.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}
