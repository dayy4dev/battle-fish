using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [Header("Movement & Damage")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifeTime = 4f;

    [Header("Ownership")]
    [Tooltip("Isi 'Player' atau 'Enemy' di Inspector jika tidak memanggil Initialize()")]
    [SerializeField] private string ownerTag = "Player";

    [Header("Ignored Tags")]
    [SerializeField] private string groundTag = "Ground";

    private bool hasHit;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (hasHit) return;

        // Sesuaikan arah gerak dengan sumbu depan objek/proyektil kamu
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self);
    }

    public void Initialize(string shooterTag, float customDamage, float customSpeed)
    {
        if (!string.IsNullOrWhiteSpace(shooterTag))
        {
            ownerTag = shooterTag;
        }

        damage = Mathf.Max(0f, customDamage);
        speed = Mathf.Max(0f, customSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        // Hindari error CompareTag jika ownerTag kosong atau belum diset
        if (!string.IsNullOrEmpty(ownerTag) && HasTagInHierarchy(other, ownerTag))
        {
            return;
        }

        // Hindari error jika tag "Ground" belum ada di Tag Manager
        if (!string.IsNullOrEmpty(groundTag) && HasTagInHierarchy(other, groundTag))
        {
            return;
        }

        // Cari Health di objek yang kena, anak-anaknya, atau induknya (berguna jika kena child Visual)
        Health targetHealth = other.GetComponent<Health>()
            ?? other.GetComponentInParent<Health>()
            ?? other.GetComponentInChildren<Health>();

        if (targetHealth != null)
        {
            targetHealth.TakeDamage(damage);
        }

        hasHit = true;
        Destroy(gameObject);
    }

    private bool HasTagInHierarchy(Collider col, string targetTag)
    {
        Transform current = col.transform;
        while (current != null)
        {
            if (current.CompareTag(targetTag))
            {
                return true;
            }
            current = current.parent;
        }
        return false;
    }
}
