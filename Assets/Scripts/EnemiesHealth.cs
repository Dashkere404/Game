using UnityEngine;
using UnityEngine.U2D;

public class EnemiesHealth : MonoBehaviour
{
    [Header("Здоровье")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("UI")]
    public UnityEngine.UI.Image healthBarFill;

    [Header("Эффекты")]
    public float flashDuration = 0.1f;  // Длительность мигания при ударе
    public float invincibilityTime = 1f; // Время неуязвимости после удара
    private bool isInvincible = false;

    private SpriteRenderer sprite;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        sprite = GetComponent<SpriteRenderer>();

    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;
        currentHealth -= damage;
        // Визуальный эффект мигания
        if (sprite != null)
        {
            StartCoroutine(Flash());
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        UpdateHealthBar();
        Debug.Log($"Враг получил урон! Текущее здоровье: {currentHealth}");
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }
    // Мигание красным при получении урона
    System.Collections.IEnumerator Flash()
    {
        isInvincible = true;
        Color original = sprite.color;
   
        if (sprite != null)
        {
            for (float i = 0; i < invincibilityTime; i += 0.2f)
            {
                sprite.color = Color.red;
                yield return new WaitForSeconds(flashDuration);
                sprite.color = original;

            }
            sprite.enabled = true;
        }
        else
        {
            yield return new WaitForSeconds(invincibilityTime);
        }

        isInvincible = false;
    }

    void Die()
    {
        Debug.Log("Враг умер!");
        Destroy(gameObject);
    }
}
