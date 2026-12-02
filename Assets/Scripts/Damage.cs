using UnityEngine;

public class Damage : MonoBehaviour
{
    public Transform target;
    public int damage;
    public float knockbackForce;
    public float knockbackDuration;

    public virtual void DealDamage()
    {
        Health health = target.GetComponent<Health>();
        if(health != null)
        {
            health.ReduceHealth(damage);
        }
        
        PlayerController playerController = target.GetComponent<PlayerController>();
        if(playerController != null)
        {
            playerController.Knockback(transform, knockbackForce, knockbackDuration);
        }
    }
}
