using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    protected Animator animator;
    public float range;
    public float cooldown = 1;
    public bool isAttacking;

    private float timer;

    void Start()
    {
        animator = GetComponent<Animator>();
    }
    public void Attack(Transform player)
    {
        timer =- Time.deltaTime;

        if(timer > 0)
            return;

        float distance = Vector2.Distance(transform.position, player.position);
        if(distance <= range)
        {
            isAttacking = true;
            Execute();
            timer = cooldown;
        }
    }

    protected virtual void Execute()
    {}

    public void FinishAttack()
    {
        isAttacking = false;
    }
}
