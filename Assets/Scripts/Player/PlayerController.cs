using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    public float speed;

    private Animator animator;
    private Rigidbody2D rigidbody2DPlayer;
    private Vector2 input;
    private bool isKnockback;
    private Jumpscare jumpscare;
    private PlayerInput playerInput;

    void Start()
    {
        rigidbody2DPlayer = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        jumpscare = GetComponent<Jumpscare>();
        playerInput = GetComponent<PlayerInput>();
    }

    void FixedUpdate()
    {
        if(PauseController.Pause)
        {
            rigidbody2DPlayer.linearVelocity = Vector2.zero;
            animator.SetBool("isWalking", false);
            playerInput.actions["Move"].Disable();
        }
        else
        {
            playerInput.actions["Move"].Enable();
        }
        if (!isKnockback)
        {
            rigidbody2DPlayer.linearVelocity = input * speed;
            animator.SetBool("isWalking", rigidbody2DPlayer.linearVelocity.magnitude > 0);
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();

        if (input.x != 0)
        {
            animator.SetFloat("InputX", input.x);
            animator.SetFloat("LastInputX", input.x);
        }
    }

    public void Knockback(Transform dealDamage, float knockbackForce, float knockbackDuration)
    {
        StartCoroutine(TimeForKnockback(dealDamage, knockbackForce, knockbackDuration));
    }

    IEnumerator TimeForKnockback(Transform dealDamage, float knockbackForce, float knockbackDuration)
    {
        isKnockback = true;

        animator.SetTrigger("damage");

        Vector2 direction = (transform.position - dealDamage.position);
        rigidbody2DPlayer.linearVelocity = direction * knockbackForce;

        yield return new WaitForSeconds(knockbackDuration);

        rigidbody2DPlayer.linearVelocity = Vector2.zero;
        isKnockback = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Vector2 direction = collision.contacts[0].normal;
            rigidbody2DPlayer.position += direction * 0.1f;

            StartCoroutine(JumpscareTime(jumpscare.time));
        }
    }

    IEnumerator JumpscareTime(float time)
    {
        jumpscare.Setup(time, jumpscare.img);
        PauseController.SetPause(true);
        yield return new WaitForSeconds(time);
        PauseController.SetPause(false);
    }
}