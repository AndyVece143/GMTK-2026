using UnityEngine;

public class SpikeBall : MonoBehaviour
{
    public float speed;
    public float horizontalSpeed;
    public Rigidbody2D body;
    public LaptopPlayer player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = LaptopPlayer.FindAnyObjectByType<LaptopPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.state == LaptopPlayer.State.Standard)
        {
            body.linearVelocity = new Vector2(-horizontalSpeed, speed);
        }
        else
        {
            body.linearVelocity = new Vector2(0,0);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Go switch");
        if (collision.gameObject.tag == "Switch")
        {
            Debug.Log("switc");
            speed *= -1;
        }
    }
}
