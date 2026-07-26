using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    private Vector3 offset = new Vector3(0f, 0f, -10f);
    private float smoothTime = 0.15f;
    private Vector3 velocity = Vector3.zero;

    public enum State
    {
        FollowPlayer,
        FollowPlayer2,
        StayStill,
    }
    public State state;
    public State initialState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case State.FollowPlayer:
                FollowPlayer();
                break;
            case State.FollowPlayer2:
                FollowPlayer2();
                break;
            case State.StayStill:
                break;
        }
    }

    private void FollowPlayer()
    {
        Vector3 targetPosition = player.position + offset;
        targetPosition.y = 0;

        if (targetPosition.x < 0)
        {
            targetPosition.x = 0;
        }

        if (targetPosition.x > 5.5f)
        {
            targetPosition.x = 5.5f;
        }
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }

    private void FollowPlayer2()
    {
        transform.position = new Vector3(30, 0, transform.position.z);
    }
}
