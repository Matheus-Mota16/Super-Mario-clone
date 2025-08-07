using UnityEngine;

public class Mário : MonoBehaviour
{
    public int max_hp;
    public int hp;


    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rb;
    public Animator anim;
    public float speed;
    public float jumpForce;

    private Vector2 direction;

    void Update()
    {
        direction = new Vector2(Input.GetAxis("Horizontal") * speed, rb.linearVelocity.y);

        if (Input.GetAxis("Horizontal") > 0)
        {
            spriteRenderer.flipX = false;
        }

        if (Input.GetAxis("Horizontal") < 0)
        {
            spriteRenderer.flipX = true;
        }

        if (Input.GetButtonDown("Jump"))
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = direction;

        if(direction.sqrMagnitude > 0)
        {
            anim.Play("run");
        }
        else
        {
            anim.Play("idle");
        }
    }
}
