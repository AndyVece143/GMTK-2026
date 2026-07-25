using UnityEngine;

public class Cabinet : MonoBehaviour
{
    public Player player;
    public string[] noKey;
    public string[] getScissors;
    public string[] scissorsGot;
    public InspectBox inspectBox;

    public bool interactable;
    public BoxCollider2D boxCollider;
    public int react;
    public CameraController mainCamera;
    public bool checker = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = Player.FindAnyObjectByType<Player>();
        boxCollider = GetComponent<BoxCollider2D>();
        mainCamera = CameraController.FindAnyObjectByType<CameraController>();
        interactable = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (boxCollider.IsTouching(player.boxCollider))
        {
            if (Input.GetKeyDown(KeyCode.Space) && interactable == true && player.state != Player.State.NoMove)
            {
                interactable = false;
                player.inspectIcon.enabled = false;
                mainCamera.state = CameraController.State.StayStill;
                player.StopMoving(react);
                InspectBox newInspectBox = Instantiate(inspectBox);

                if (player.toolProgress == 0)
                {
                    newInspectBox.lines = noKey;

                }
                else if (player.toolProgress == 1)
                {
                    newInspectBox.lines = getScissors;
                    player.toolProgress++;
                    checker = true;
                }
                else
                {
                    newInspectBox.lines = scissorsGot;
                }
                interactable = true;
            }
        }
    }
}
