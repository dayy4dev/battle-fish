using System.Collections;
using UnityEngine;

public class EnemyRanged : EnemyBase
{
    [Header("Ranged Attack Settings")]
    [SerializeField] private float windUpTime = 0.4f;
    [SerializeField] private float keepDistance = 5f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 9f;
    [SerializeField] private int damage = 8;

    protected override void MoveTowardTarget()
    {
        float distance = GetHorizontalDistance(transform.position, target.position);
        Vector3 dir = GetHorizontalDirection(transform.position, target.position);

        // Kalau terlalu mepet, mundur dikit biar punya jarak nembak
        if (distance < keepDistance)
        {
            transform.position -= dir * (moveSpeed * 0.7f) * Time.deltaTime;
        }
        else
        {
            transform.position += dir * moveSpeed * Time.deltaTime;
        }
    }

    protected override void StartAttack()
    {
        StartCoroutine(RangedAttackRoutine());
    }

    private IEnumerator RangedAttackRoutine()
    {
        isAttacking = true;

        yield return new WaitForSeconds(windUpTime);

        if (projectilePrefab != null && target != null)
        {
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            Vector3 shootDir = GetHorizontalDirection(spawnPos, target.position);

            GameObject projObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            if (projObj.TryGetComponent(out EnemyProjectile proj))
            {
                proj.Initialize(shootDir, projectileSpeed, damage, playerTag);
            }
        }

        FinishAttack();
    }
}
