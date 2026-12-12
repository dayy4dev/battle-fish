using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 4f;

    private Vector3 direction;
    private float speed;
    private int damage;
    private string targetTag;

    public void Initialize(Vector3 dir, float moveSpeed, int dmg, string playerTag)
    {
        direction = dir.normalized;
        speed = moveSpeed;
        damage = dmg;
        targetTag = playerTag;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            other.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            // Nabrak obstacle/tembok solid
            Destroy(gameObject);
        }
    }
}

