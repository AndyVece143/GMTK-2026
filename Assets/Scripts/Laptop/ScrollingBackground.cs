using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]


public class ScrollingBackground : MonoBehaviour
{
    public float speed;
    public Vector2 direction;
    Image img;

    public LaptopPlayer player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        img = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.state == LaptopPlayer.State.Standard)
        {
            img.material.mainTextureOffset += direction.normalized * Time.deltaTime * speed;
        }

        //else
        //{
        //    Debug.Log("Hello");
        //    speed = 0;
        //}

    }
}
