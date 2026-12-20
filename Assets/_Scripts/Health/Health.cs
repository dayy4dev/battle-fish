using System;
using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float invulnerabilityDuration = 0.2f;
    [SerializeField] private bool destroyOnDeath = true;
    [SerializeField] private float destroyDelay = 0f;

    [Header("Optional Visual Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float flashDuration = 0.1f;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }
    public bool IsInvulnerable => isInvulnerable;

    public event Action<int, int> OnHealthChanged; // (currentHealth, maxHealth)
    public event Action<int> OnDamaged;           // (damageTaken)
    public event Action OnDied;

    private bool isInvulnerable;
    private Color baseSpriteColor = Color.white;
    private Coroutine flashRoutine;
    private Coroutine invulnRoutine;

    private void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        CurrentHealth = maxHealth;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            baseSpriteColor = spriteRenderer.color;
        }
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    // Dipanggil oleh SendMessage("TakeDamage", damage, ...) dari EnemyMelee & EnemyProjectile
    // maupun dipanggil langsung dari script serangan Player
    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0 || isInvulnerable) return;

        int appliedDamage = Mathf.Min(amount, CurrentHealth);
        CurrentHealth -= appliedDamage;

        OnDamaged?.Invoke(appliedDamage);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (spriteRenderer != null && gameObject.activeInHierarchy)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(HitFlashRoutine());
        }

        if (CurrentHealth <= 0)
        {
            Die();
            return;
        }

        if (invulnerabilityDuration > 0f && gameObject.activeInHierarchy)
        {
            if (invulnRoutine != null) StopCoroutine(invulnRoutine);
            invulnRoutine = StartCoroutine(InvulnerabilityRoutine());
        }
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0f) return;
        int rounded = Mathf.Max(1, Mathf.RoundToInt(amount));
        TakeDamage(rounded);
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(flashDuration);
        if (spriteRenderer != null && !IsDead)
        {
            spriteRenderer.color = baseSpriteColor;
        }
        flashRoutine = null;
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityDuration);
        isInvulnerable = false;
        invulnRoutine = null;
    }

    private void Die()
    {
        if (IsDead) return;
        IsDead = true;
        isInvulnerable = false;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = baseSpriteColor;
        }

        OnDied?.Invoke();

        // Nonaktifkan komponen AI / movement agar objek mati tidak terus bergerak atau menyerang
        foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
        {
            if (script != this)
            {
                script.enabled = false;
            }
        }

        if (TryGetComponent<CharacterController>(out CharacterController cc))
        {
            cc.enabled = false;
        }

        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        if (destroyOnDeath && !CompareTag("Player"))
        {
            Destroy(gameObject, Mathf.Max(0f, destroyDelay));
        }
    }
}
