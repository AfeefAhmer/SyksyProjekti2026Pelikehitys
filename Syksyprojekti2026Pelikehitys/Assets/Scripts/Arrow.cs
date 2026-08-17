using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifeTime = 5f;

    private Vector2 direction;

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HitPlayer(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HitPlayer(collision.gameObject);
    }

    private void HitPlayer(GameObject other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(other);
            Destroy(gameObject);
        }
    }
}