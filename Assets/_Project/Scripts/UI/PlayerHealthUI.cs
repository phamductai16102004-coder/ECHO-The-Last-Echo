
using UnityEngine;
using TMPro;
using System.Text;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public TMP_Text healthText;

    void Start()
    {
        if (playerHealth == null)
        {
            playerHealth =
                FindAnyObjectByType<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            Debug.LogWarning(
                "PlayerHealth not found!"
            );

            return;
        }

        playerHealth.OnHealthChanged += UpdateHealthUI;

        UpdateHealthUI(
            playerHealth.currentHealth,
            playerHealth.maxHealth
        );
    }

    void UpdateHealthUI(
        int currentHealth,
        int maxHealth
    )
    {
        if (healthText == null)
            return;

        StringBuilder builder =
            new StringBuilder();

        for (int i = 0; i < maxHealth; i++)
        {
            if (i < currentHealth)
            {
                builder.Append(
                    "<color=#EF626C>♥</color> "
                );
            }
            else
            {
                builder.Append(
                    "<color=#50505A>♥</color> "
                );
            }
        }

        healthText.text = builder.ToString();
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -=
                UpdateHealthUI;
        }
    }
}
