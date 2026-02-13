using UnityEngine;

public class Food : MonoBehaviour
{
    public int attackPoint = 20;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Hit " + other.gameObject.name);
        //var health = other.gameObject.GetComponent<HealthV1>();
        if (other.gameObject.TryGetComponent<HealthV1>(out HealthV1 health))
        {
            health.TakeDamage(attackPoint);
        }
        Destroy(gameObject);
    }
}
