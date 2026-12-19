
using UnityEngine;

public class Melee : EnemyAttack
{
    protected override void Execute()
    {
        animator.SetTrigger("Attack");
    }
}
