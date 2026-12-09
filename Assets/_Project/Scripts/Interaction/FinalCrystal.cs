
using UnityEngine;
using TMPro;
using System.Collections;

public class FinalCrystal : EchoInteractable
{
    [Header("References")]
    public LevelManager levelManager;
    public PlayerHealth playerHealth;
    public EnemyHealth finalGuardian;
    public BoxCollider2D victoryZone;
    public EchoSwitch requiredSwitch;

    [Header("Victory Settings")]
    public bool requireGuardianDefeated = true;
    public bool requireSwitchActivated = true;

    [Header("Visual Settings")]
    public SpriteRenderer crystalRenderer;
    public Color activatedColor = Color.white;
    public TMP_Text hintText;
    public float hintDuration = 3f;

    [Header("Runtime Status")]
    public bool isActivated;

    private bool guardianAssigned;
    private Coroutine hintCoroutine;

    void Start()
    {
        isActivated = false;
        guardianAssigned = finalGuardian != null;

        if (levelManager == null)
            levelManager =
                FindAnyObjectByType<LevelManager>();

        if (playerHealth == null)
            playerHealth =
                FindAnyObjectByType<PlayerHealth>();

        if (hintText != null)
            hintText.gameObject.SetActive(false);
    }

    public override void ActivateEcho()
    {
        if (isActivated || Time.timeScale == 0f)
            return;

        if (levelManager == null ||
            playerHealth == null ||
            playerHealth.isDead)
            return;

        // Kiem tra Player da den dien tho.
        if (!IsPlayerInsideZone())
        {
            Debug.Log("Reach the final crystal first!");
            return;
        }

        // Kiem tra Guardian.
        if (requireGuardianDefeated)
        {
            if (!guardianAssigned)
            {
                Debug.LogWarning(
                    "Final Guardian is not assigned!"
                );
                return;
            }

            if (finalGuardian != null &&
                !finalGuardian.isDead)
            {
                ShowHint("Defeat the guardian first!");
                return;
            }
        }

        // Kiem tra cong cuoi.
        if (requireSwitchActivated)
        {
            if (requiredSwitch == null ||
                !requiredSwitch.isActivated)
            {
                ShowHint("Activate the ancient gate first!");
                return;
            }
        }

        // Kich hoat thanh cong.
        isActivated = true;

        if (hintCoroutine != null)
            StopCoroutine(hintCoroutine);

        if (hintText != null)
            hintText.gameObject.SetActive(false);

        if (crystalRenderer != null)
            crystalRenderer.color = activatedColor;

        Debug.Log("FINAL CRYSTAL ACTIVATED!");

        levelManager.CompleteLevel();
    }

    private bool IsPlayerInsideZone()
    {
        if (victoryZone == null ||
            !victoryZone.enabled ||
            !victoryZone.gameObject.activeInHierarchy)
            return false;

        return victoryZone.OverlapPoint(
            playerHealth.transform.position
        );
    }

    private void ShowHint(string message)
    {
        if (hintText == null)
            return;

        if (hintCoroutine != null)
            StopCoroutine(hintCoroutine);

        hintCoroutine =
            StartCoroutine(HintRoutine(message));
    }

    private IEnumerator HintRoutine(string message)
    {
        hintText.text = message;
        hintText.gameObject.SetActive(true);

        yield return new WaitForSeconds(hintDuration);

        hintText.gameObject.SetActive(false);
        hintCoroutine = null;
    }
}
