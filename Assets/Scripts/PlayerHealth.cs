using UnityEngine;

public class PlayerHealth: MonoBehaviour
{
    [Header("Здоровье")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI")]
    public UnityEngine.UI.Image healthBarFill;

    [Header("Эффекты")]
    public float invincibilityTime = 1f; // Время неуязвимости после удара
    private bool isInvincible = false;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;
        currentHealth -= damage;
        StartCoroutine(Invincibility());

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        UpdateHealthBar();
        Debug.Log($"Получен урон! Текущее здоровье: {currentHealth}");
    }

    void UpdateHealthBar()
    {
        if(healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    System.Collections.IEnumerator Invincibility()
    {
        isInvincible = true;

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            for (float i = 0; i < invincibilityTime; i += 0.2f)
            {
                sprite.enabled = !sprite.enabled;
                yield return new WaitForSeconds(0.1f);
            }
            sprite.enabled = true;
        }
        else
        {
            yield return new WaitForSeconds(invincibilityTime);
        }

        isInvincible = false;
    }
    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        UpdateHealthBar();
    }
    void Die()
    {
        Debug.Log("Игрок умер!");
        Destroy(gameObject);

    }
}
