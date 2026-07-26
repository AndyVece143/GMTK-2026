using UnityEngine;

public class WinBox : MonoBehaviour
{
    public float speed;
    public LaptopPlayer player;
    public Rigidbody2D body;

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
            body.linearVelocity = new Vector2(-speed, 0);
        }
        else
        {
            body.linearVelocity = new Vector2(0, 0);
        }
    }
}
