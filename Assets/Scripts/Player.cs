using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    private Rigidbody2D body;
    public BoxCollider2D boxCollider;
    public Animator anim;
    public enum State
    {
        Standard,
        NoMove,
    }
    public State state;

    public SpriteRenderer inspectIcon;
    public SpriteRenderer goIcon;
    public bool keyGotten;
    public int toolProgress = 0;
    public bool usbGotten;
    public bool extraKeyGotten;
    public bool drink = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();

        inspectIcon.enabled = false;
        goIcon.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case State.Standard:
                Movement();
                break;
            case State.NoMove:
                break;
        }
        IconRotations();
    }

    private void Movement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        body.linearVelocity = new Vector2(horizontalInput * speed, verticalInput * speed);

        //Flip Sprite
        if (horizontalInput > 0.01f)
        {
            transform.localScale = Vector3.one;
        }

        else if (horizontalInput < -0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        anim.SetBool("move", horizontalInput != 0 || verticalInput != 0);
    }

    public void StopMoving(int react)
    {
        body.linearVelocity = new Vector2(0, 0);
        state = State.NoMove;
        anim.SetInteger("react", react);
    }

    public void StartMoving()
    {
        state = State.Standard;
        anim.SetInteger("react", 0);
    }

    private void IconRotations()
    {
        if (transform.localScale.x == 1)
        {
            inspectIcon.transform.localScale = Vector3.one;
            //talkIcon.transform.localScale = Vector3.one;
            goIcon.transform.localScale = Vector3.one;
        }

        if (transform.localScale.x == -1)
        {
            inspectIcon.transform.localScale = new Vector3(-1, 1, 1);
            //talkIcon.transform.localScale = new Vector3(-1, 1, 1);
            goIcon.transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Inspect" && state != State.NoMove)
        {
            inspectIcon.enabled = true;

            if (collision.gameObject.GetComponent("InteractableObject") as InteractableObject != null)
            {
                if (collision.gameObject.GetComponent<InteractableObject>().checker == false)
                {
                    inspectIcon.color = Color.white;
                }
                else
                {
                    inspectIcon.color = Color.gray;
                }
            }

            if (collision.gameObject.GetComponent("Safe") as Safe != null)
            {
                if (keyGotten == true)
                {
                    inspectIcon.color = Color.gray;
                }
            }

            if (collision.gameObject.GetComponent("TrashCan") as TrashCan != null)
            {
                if (collision.gameObject.GetComponent<TrashCan>().checker == false)
                {
                    inspectIcon.color = Color.white;
                }
                else
                {
                    inspectIcon.color = Color.gray;
                }
            }

            if (collision.gameObject.GetComponent("Cabinet") as Cabinet != null)
            {
                if (collision.gameObject.GetComponent<Cabinet>().checker == false)
                {
                    inspectIcon.color = Color.white;
                }
                else
                {
                    inspectIcon.color = Color.gray;
                }
            }

            if (collision.gameObject.GetComponent("JumpForce") as JumpForce != null)
            {
                if (collision.gameObject.GetComponent<JumpForce>().checker == false)
                {
                    inspectIcon.color = Color.white;
                }
                else
                {
                    inspectIcon.color = Color.gray;
                }
            }

            if (collision.gameObject.GetComponent("Bookshelf") as Bookshelf != null)
            {
                if (collision.gameObject.GetComponent<Bookshelf>().checker == false)
                {
                    inspectIcon.color = Color.white;
                }
                else
                {
                    inspectIcon.color = Color.gray;
                }
            }

            if (collision.gameObject.GetComponent("Laptop") as Laptop != null)
            {
                if (collision.gameObject.GetComponent<Laptop>().gameWon == false)
                {
                    inspectIcon.color = Color.white;
                }
                else
                {
                    inspectIcon.color = Color.gray;
                }
            }

            if (collision.gameObject.GetComponent("CoolDrinks") as CoolDrinks != null)
            {
                if (collision.gameObject.GetComponent<CoolDrinks>().checker == false)
                {
                    inspectIcon.color = Color.white;
                }
                else
                {
                    inspectIcon.color = Color.gray;
                }
            }

            if (collision.gameObject.GetComponent("SecretBox") as SecretBox != null)
            {
                if (collision.gameObject.GetComponent<SecretBox>().checker == false)
                {
                    inspectIcon.color = Color.white;
                }
                else
                {
                    inspectIcon.color = Color.gray;
                }
            }
        }

        if (collision.gameObject.tag == "Door" && state != State.NoMove)
        {
            goIcon.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Inspect")
        {
            inspectIcon.color = Color.white;
            inspectIcon.enabled = false;

        }
        if (collision.gameObject.tag == "Door")
        {
            goIcon.enabled = false;
        }
    }
}
