using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public EnemyMoviment enemyMoviment;
    public EnemyAttack enemyAttack;
    
    public Transform player;

    private void Update()
    {
        enemyAttack.Attack(player);
    }
    private void FixedUpdate()
    {
        enemyMoviment.Move(player, enemyAttack.isAttacking); 
    }
}
