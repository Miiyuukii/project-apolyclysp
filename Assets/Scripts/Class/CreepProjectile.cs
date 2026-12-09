using UnityEngine;

public class CreepProjectile : BaseBehaviour
{
    [SerializeField] private float speed = 6f;
    private Facility target;
    private int damage;

    public void Initialize(Facility targetFacility, int dmg)
    {
        target = targetFacility;
        damage = dmg;
    }

    void Update()
    {
        float dt = GameSystem.DeltaTime;
        if (dt <= 0f) return;

        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 targetPos = target.transform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * dt);

        if (Vector3.Distance(transform.position, targetPos) <= 0.1f)
        {
            target.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            Destroy(gameObject);
        }
    }
}