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

    // function: Awake
    // purpose: Initializes the player's health and sets up references to the flash effect and health bar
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

    // function: Start
    // purpose: Initializes the health bar's RectTransform for later use in updating its size based on current health
    private void Start()
    {
        healthBarRect = healthBar.GetComponent<RectTransform>();
    }

    // function: TakeDamage
    // purpose: Reduces the player's health by the specified damage amount, triggers flash effect, and checks for death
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

    // function: Heal
    // purpose: Restores the player's health by the specified amount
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

    // function: ResetHealth
    // purpose: Resets the player's health to maximum and updates the health bar accordingly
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