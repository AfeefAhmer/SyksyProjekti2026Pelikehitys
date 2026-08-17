using UnityEngine;

public class ArrowShooter : MonoBehaviour
{
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private float shootInterval = 2f;

    private float shootTimer;

    private void Update()
    {
        shootTimer -= Time.deltaTime;

        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootInterval;
        }
    }

    private void Shoot()
    {
        GameObject arrow = Instantiate(
            arrowPrefab,
            transform.position,
            Quaternion.identity
        );

        Arrow arrowScript = arrow.GetComponent<Arrow>();

        if (arrowScript != null)
        {
            // Ammu suoraan vasemmalle
            arrowScript.SetDirection(Vector2.left);
        }
    }
}