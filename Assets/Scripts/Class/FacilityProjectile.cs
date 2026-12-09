using UnityEngine;

public class FacilityProjectile : BaseBehaviour
{
    public int Damage;
    [SerializeField] float Speed;
    void Update()
    {
        transform.position += new Vector3(1, 0, 0) * Speed * GameSystem.DeltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Creep>(out var c))
        {
            c.TakeDamage(Damage);
            Destroy(gameObject);
        }
    }
}
