using UnityEngine;

public class JumpForce : MonoBehaviour
{
    public Player player;
    public string[] noScissors;
    public string[] getCode;
    public string[] codeGot;
    public InspectBox inspectBox;

    public bool interactable;
    public BoxCollider2D boxCollider;
    public int react;
    public CameraController mainCamera;
    public bool checker = false;
    public GameManager manager;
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

                if (player.toolProgress == 0 || player.toolProgress == 1)
                {
                    newInspectBox.lines = noScissors;

                }
                else if (player.toolProgress == 2)
                {
                    getCode[3] = manager.progressCode;
                    newInspectBox.lines = getCode;
                    player.toolProgress++;
                    checker = true;
                }
                else
                {
                    codeGot[0] = "The code on the blue paper was " + manager.progressCode + ".";
                    newInspectBox.lines = codeGot;
                }
                interactable = true;
            }
        }
    }
}
