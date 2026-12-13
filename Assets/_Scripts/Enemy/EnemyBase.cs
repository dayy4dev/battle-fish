using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Chase,
        Attack,
        Cooldown
    }

    [Header("Target & Visual")]
    [SerializeField] protected Transform target;
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected string playerTag = "Player";

    [Header("Ranges & Speed")]
    [SerializeField] protected float detectionRange = 10f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float moveSpeed = 3.5f;
    [SerializeField] protected float attackCooldown = 1.2f;

    protected EnemyState currentState = EnemyState.Idle;
    protected float cooldownTimer;
    protected bool isAttacking;

    protected virtual void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }
    }

    protected virtual void Update()
    {
        if (target == null) return;

        float distance = GetHorizontalDistance(transform.position, target.position);
        UpdateSpriteFlip();

        if (isAttacking) return;

        switch (currentState)
        {
            case EnemyState.Idle:
                if (distance <= detectionRange)
                {
                    currentState = EnemyState.Chase;
                }
                break;

            case EnemyState.Chase:
                if (distance > detectionRange)
                {
                    currentState = EnemyState.Idle;
                }
                else if (distance <= attackRange)
                {
                    currentState = EnemyState.Attack;
                    StartAttack();
                }
                else
                {
                    MoveTowardTarget();
                }
                break;

            case EnemyState.Attack:
                // Diatur oleh StartAttack() di child class
                break;

            case EnemyState.Cooldown:
                cooldownTimer -= Time.deltaTime;
                if (cooldownTimer <= 0f)
                {
                    currentState = distance <= detectionRange ? EnemyState.Chase : EnemyState.Idle;
                }
                break;
        }
    }

    protected virtual void MoveTowardTarget()
    {
        Vector3 dir = GetHorizontalDirection(transform.position, target.position);
        transform.position += dir * moveSpeed * Time.deltaTime;
    }

    protected virtual void UpdateSpriteFlip()
    {
        if (spriteRenderer == null) return;

        float dx = target.position.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.05f)
        {
            spriteRenderer.flipX = dx < 0f;
        }
    }

    protected void FinishAttack()
    {
        isAttacking = false;
        cooldownTimer = attackCooldown;
        currentState = EnemyState.Cooldown;
    }

    protected abstract void StartAttack();

    protected float GetHorizontalDistance(Vector3 a, Vector3 b)
    {
        Vector2 posA = new Vector2(a.x, a.z);
        Vector2 posB = new Vector2(b.x, b.z);
        return Vector2.Distance(posA, posB);
    }

    protected Vector3 GetHorizontalDirection(Vector3 from, Vector3 to)
    {
        Vector3 dir = new Vector3(to.x - from.x, 0f, to.z - from.z);
        return dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector3.zero;
    }
}
