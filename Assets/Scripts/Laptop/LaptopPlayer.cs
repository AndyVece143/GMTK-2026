using UnityEngine;

public class LaptopPlayer : MonoBehaviour
{
    public float jumpForce;
    public float speed;
    private Rigidbody2D body;
    public BoxCollider2D boxCollider;
    [SerializeField] private LayerMask groundLayer;
    public float jumpTime;
    public float jumpTimeCounter;
    private bool isJumping;

    public enum State
    {
        Standard,
        Win,
        Hurt,
    }
    public State state;

    public Animator anim;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip hurtSound;
    //public bool cannotJump;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case State.Standard:
                Movement();
                break;
            case State.Hurt:
                Hurt();
                break;
            case State.Win:
                Win();
                break;
        }
    }

    private void Movement()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            SoundManager.instance.PlaySound(jumpSound);
            isJumping = true;
            jumpTimeCounter = jumpTime;
            JumpForceMethod();
        }

        if (Input.GetKey(KeyCode.Space) && isJumping == true)
        {
            if (jumpTimeCounter > 0)
            {
                JumpForceMethod();
                jumpTimeCounter -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            isJumping = false;
        }
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Debug.Log("Jump");
        //    JumpForceMethod();
        //}
        anim.SetBool("grounded", IsGrounded());
        anim.SetBool("falling", IsFalling());
    }

    private void Hurt()
    {
        anim.SetBool("hurt", true);
        transform.position += new Vector3(-2.0f, 5.0f, 0) * Time.deltaTime;
        transform.Rotate(Vector3.forward * (1000 * Time.deltaTime));
    }

    private void Win()
    {
        anim.SetBool("win", true);
    }

    private void JumpForceMethod()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
    }

    public bool IsGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    public bool IsFalling()
    {
        if (body.linearVelocity.y < 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Spike" && state != State.Hurt)
        {
            SoundManager.instance.PlaySound(hurtSound);
            state = State.Hurt;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Win")
        {
            state = State.Win;
        }
    }
}
