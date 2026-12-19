using Unity.VisualScripting;
using UnityEngine;

public class EnemyKeepDistance : EnemyMoviment
{

    public float fleeSpeedMultiplier = 1.5f;
    private bool retreating;

    public override void Move(Transform target, bool isAttacking)
    {
        if (isAttacking)
        {
            rigidbody2DEnemy.linearVelocity = Vector2.zero;
            SetWalking(false);
            SetIdle(false);
            return;
        }

        Vector2 directionToPlayer = (target.position - transform.position).normalized;
        float distance = Vector2.Distance(transform.position, target.position);

        //FlipVerify(directionToPlayer.x);

        if (!retreating && distance < minDistance)
        {
            retreating = true;
        }
        if (retreating && distance >= safeDistance)
        {
            retreating = false;
        }

        if (retreating)
        {
            FlipVerify(-directionToPlayer.x);
            rigidbody2DEnemy.linearVelocity = -directionToPlayer * (speed * fleeSpeedMultiplier);
            SetWalking(true);
            SetIdle(false);
        }
        else
        {
            if (distance < safeDistance && distance >= minDistance)
            {
                FlipVerify(directionToPlayer.x);
                rigidbody2DEnemy.linearVelocity = Vector2.zero;
                SetWalking(false);
                SetIdle(true);
            }
            else if(distance >= safeDistance )
            {
                FlipVerify(directionToPlayer.x);
                rigidbody2DEnemy.linearVelocity = directionToPlayer * speed;
                SetWalking(true);
                SetIdle(false);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!retreating)
            return;
        if (collision.gameObject.CompareTag("Wall"))
        {
            retreating = false;
            rigidbody2DEnemy.linearVelocity = Vector2.zero;
            Debug.Log("Wall");
            SetWalking(false);
            SetIdle(true);
        }
    }
}
