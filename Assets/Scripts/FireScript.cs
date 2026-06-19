using UnityEngine;

public class FireScript : MonoBehaviour
{
    public int damage = 30;
    public float knockbackForce = 15f; // Сила отбрасывания

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        PlayerController controller = other.GetComponent<PlayerController>();

        if (playerHealth != null && rb != null)
        {
            // 1. Урон
            playerHealth.TakeDamage(damage);

            // 2. Направление от костра к коту (по X)
            float dirX = Mathf.Sign(other.transform.position.x - transform.position.x);
            if (dirX == 0) dirX = 1;

            // 3. ПРЯМОЕ задание скорости — работает всегда, без исключений
            rb.linearVelocity = new Vector2(dirX * knockbackForce, 5f);

            // 4. Блокируем управление на 0.3 секунды
            if (controller != null)
            {
                controller.SetKnockback(0.3f);
            }
  

            Debug.Log($"Кот Отброшен! dirX={dirX}, скорость={rb.linearVelocity}");
        }
    }
}