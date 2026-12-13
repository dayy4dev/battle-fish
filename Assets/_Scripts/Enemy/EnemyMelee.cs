using System.Collections;
using UnityEngine;

public class EnemyMelee : EnemyBase
{
    [Header("Melee Attack Settings")]
    [SerializeField] private float windUpTime = 0.35f;
    [SerializeField] private float hitOffsetForward = 1.1f;
    [SerializeField] private float hitRadius = 1.0f;
    [SerializeField] private int damage = 10;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Color telegraphColor = Color.red;

    private Color originalColor;

    protected override void Start()
    {
        base.Start();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    protected override void StartAttack()
    {
        StartCoroutine(MeleeAttackRoutine());
    }

    private IEnumerator MeleeAttackRoutine()
    {
        isAttacking = true;

        // Telegraph / ancang-ancang sebelum mukul
        if (spriteRenderer != null)
        {
            spriteRenderer.color = telegraphColor;
        }

        yield return new WaitForSeconds(windUpTime);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        // Hitbox serangan di arah horizontal ke target
        Vector3 attackDir = GetHorizontalDirection(transform.position, target.position);
        Vector3 hitCenter = transform.position + attackDir * hitOffsetForward;

        Collider[] hits = Physics.OverlapSphere(hitCenter, hitRadius, playerLayer);
        foreach (Collider hit in hits)
        {
            // Sesuaikan nama method damage di script Player kalian, misal TakeDamage(damage)
            hit.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        }

        FinishAttack();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Vector3 dir = target != null
            ? GetHorizontalDirection(transform.position, target.position)
            : transform.forward;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + dir * hitOffsetForward, hitRadius);
    }
}
