using UnityEngine;

public class TrashCan : MonoBehaviour
{
    public Player player;
    public string[] getCabinetKey;
    public string[] keyGot;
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
                    newInspectBox.lines = getCabinetKey;
                    player.toolProgress++;
                    checker = true;
                }
                else
                {
                    newInspectBox.lines = keyGot;
                }
                interactable = true;
            }
        }
    }
}
