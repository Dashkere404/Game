using UnityEngine;
using UnityEngine.InputSystem.XR;

public class DogAiScript : MonoBehaviour
{
    [Header("Настройки патруля")]
    public Transform pointA;
    public Transform pointB;
    public float patrolSpeed = 2f;

    [Header("Настройки преследования")]
    public float detectionRange = 5f;      // Расстояние, на котором видит игрока
    public float chaseSpeed = 5f;        // Скорость преследования

    [Header("Настройки урона")]
    public int damage = 30;

    [Header("Настройки отбрасывания")]
    public float knockbackForce = 10f;

    [Header("Настройки прыжка при убийстве")]
    public float bounceForce = 3f;

    [Header("Настройки падения")]
    public float deathYThreshold = -10f; 

    private Transform player;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private bool isChasing = false;
    private Transform currentPatrolTarget;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (pointA != null && pointB != null)
        {
            currentPatrolTarget = pointB;
            transform.position = pointA.position;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Проверяем, видим ли игрока
        if (distanceToPlayer <= detectionRange)
        {
            isChasing = true;
        }

        // Поведение
        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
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

    void ChasePlayer()
    {
        // Движение к игроку (враг двигается только по оси Х, потому что не умеет летать)
        Vector2 targetPosition = new Vector2(player.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, chaseSpeed * Time.deltaTime);

        // Поворот к игроку
        float direction = player.position.x - transform.position.x;
        spriteRenderer.flipX = direction < 0;

        // Проверка на атаку (если очень близко)
        if (Vector2.Distance(transform.position, player.position) < 1f)
        {
            Attack();
        }
    }

    void Attack()
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        PlayerController controller = player.GetComponent<PlayerController>();

        if (playerHealth == null || rb == null) return;

        // Определяем точку контакта
        Vector2 contactPoint = player.transform.position;

        // Если кот выше верхней границы коллайдера врага — это прыжок сверху
        BoxCollider2D enemyCollider = GetComponent<BoxCollider2D>();
        float enemyTop = transform.position.y + (enemyCollider != null ? enemyCollider.size.y * enemyCollider.transform.localScale.y / 2 : 0.5f);

        bool isAttackingFromTop = contactPoint.y > enemyTop - 0.3f;
        if (isAttackingFromTop)
        {

            EnemiesHealth enemyHealth = GetComponent<EnemiesHealth>();

            if (enemyHealth != null)
            {
                // Наносим 1 урон за прыжок
                enemyHealth.TakeDamage(1);
            }
            else
            {
                // Если скрипта здоровья нет — убиваем сразу (для совместимости)
                Destroy(gameObject);
            }
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 1.3f, bounceForce);
            if (controller != null)
            {
                controller.SetKnockback(0.3f);
            }
        }
        else
        {
            playerHealth.TakeDamage(damage);

            float dirX = Mathf.Sign(player.transform.position.x - transform.position.x);
            if (dirX == 0) dirX = 1;

            rb.linearVelocity = new Vector2(dirX * knockbackForce, 5f);

            if (controller != null)
            {
                controller.SetKnockback(0.3f);
            }
            Debug.Log($"Собака атакует! - {damage} HP");
        }
        
    }

    // Визуализация радиусов в редакторе
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(pointA.position, pointB.position);
        }
    }
}