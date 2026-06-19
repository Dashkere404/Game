using UnityEngine;

public class CannedFishScript : MonoBehaviour
{
    [Header("Настройки лечения")]
    public int healAmount = 20;

    [Header("Эффекты")]
    public bool destroyOnPickup = true;

    // Срабатывает 1 раз, когда объект пересекает зону триггера, other - инфа об объекте, который пересёк триггер
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount);
            Debug.Log($"Кот съел консервы! + {healAmount} HP");
            if (destroyOnPickup)
            {
                Destroy(gameObject);
            }
        }
    }

}

