using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    [Header("Hit Effects")]
    [SerializeField] private SimpleFlash flashEffect;

    [Header("Stats Bar")]
    [SerializeField] private GameObject healthBar;

    private RectTransform healthBarRect;
    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (flashEffect == null)
        {
            flashEffect =
                GetComponent<SimpleFlash>();

            if (flashEffect == null)
            {
                flashEffect =
                    GetComponentInChildren<SimpleFlash>();
            }
        }
    }

    private void Start()
    {
        healthBarRect = healthBar.GetComponent<RectTransform>();
    }


    public void TakeDamage(int damage)
    {
        if (IsDead)
            return;

        currentHealth -= damage;
        currentHealth =
            Mathf.Max(currentHealth, 0);
        healthBarRect.sizeDelta = new Vector2(healthBarRect.sizeDelta.x, currentHealth*2.2f);

        if (flashEffect != null)
        {
            flashEffect.Flash();
        }

        Debug.Log(
            "Player took damage. Health: " +
            currentHealth +
            "/" +
            maxHealth
        );

        if (currentHealth <= 0)
        {
            PlayerDeath playerDeath =
                GetComponent<PlayerDeath>();

            if (playerDeath != null)
            {
                playerDeath.Die();
            }
        }
    }

    public void Heal(float amount)
    {
        int oldHealth = currentHealth;

        currentHealth +=
            Mathf.RoundToInt(amount);

        currentHealth =
            Mathf.Min(currentHealth, maxHealth);

        int restoredAmount =
            currentHealth - oldHealth;

        healthBarRect.sizeDelta = new Vector2(healthBarRect.sizeDelta.x, currentHealth*2.2f);

        Debug.Log(
            "Player health restored by " +
            restoredAmount +
            ". Current health: " +
            currentHealth +
            "/" +
            maxHealth
        );
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        healthBarRect.sizeDelta = new Vector2(healthBarRect.sizeDelta.x, currentHealth*2.2f);

        Debug.Log(
            "Player respawned with full health: " +
            currentHealth +
            "/" +
            maxHealth
        );
    }

}