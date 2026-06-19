using UnityEngine;

public class MouseScript : MonoBehaviour
{
    [Header("Настройки патруля")]
    public Transform pointA;
    public Transform pointB;
    public float patrolSpeed = 2f;

    [Header("Настройки урона")]
    public int damage = 5;

    [Header("Настройки отбрасывания")]
    public float knockbackForce = 10f;

    [Header("Настройки прыжка при убийстве")]
    public float bounceForce = 3f;

    private Transform currentPatrolTarget;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (pointA != null && pointB != null)
        {
            currentPatrolTarget = pointB;
            transform.position = pointA.position;
        }
    }
    private void Update()
    {
        Patrol();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Доступ к объекту через collision.gameObject
        if (!collision.gameObject.CompareTag("Player")) return;

        Transform playerTransform = collision.transform;
        PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
        Rigidbody2D rb = playerTransform.GetComponent<Rigidbody2D>();
        PlayerController controller = playerTransform.GetComponent<PlayerController>();

        if (playerHealth == null || rb == null) return;

        // Определяем точку контакта
        Vector2 contactPoint = playerTransform.transform.position;

        // Если кот выше верхней границы коллайдера врага — это прыжок сверху
        BoxCollider2D enemyCollider = GetComponent<BoxCollider2D>();
        float enemyTop = transform.position.y + (enemyCollider != null ? enemyCollider.size.y * enemyCollider.transform.localScale.y / 2 : 0.5f);

        bool isAttackingFromTop = contactPoint.y > enemyTop - 0.3f;

        if (isAttackingFromTop)
        {
            Destroy(gameObject);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);

            if (controller != null)
            {
                controller.SetKnockback(0.3f);
            }
            Debug.Log("Мышь убита!");
        }
        else
        {
            playerHealth.TakeDamage(damage);

            float dirX = Mathf.Sign(collision.transform.position.x - transform.position.x);
            if (dirX == 0) dirX = 1;

            rb.linearVelocity = new Vector2(dirX * knockbackForce, 5f);

            if (controller != null)
            {
                controller.SetKnockback(0.3f);
            }
            Debug.Log($"Мышь атакует! - {damage} HP");
        }
    }

    void Patrol()
    {
        if (pointA == null || pointB == null || currentPatrolTarget == null) return;

        // Движение к текущей точке патруля
        transform.position = Vector2.MoveTowards(transform.position, currentPatrolTarget.position, patrolSpeed * Time.deltaTime);

        // Поворот в сторону движения
        float direction = currentPatrolTarget.position.x - transform.position.x;
        if (Mathf.Abs(direction) > 0.1f)
        {
            spriteRenderer.flipX = direction < 0;
        }

        // Смена точки при достижении
        if (Vector2.Distance(transform.position, currentPatrolTarget.position) < 0.2f)
        {
            currentPatrolTarget = (currentPatrolTarget == pointA) ? pointB : pointA;
        }
    }
}

