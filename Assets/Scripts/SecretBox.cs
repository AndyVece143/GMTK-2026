using UnityEngine;

public class SecretBox : MonoBehaviour
{
    public Player player;
    public string[] dialogue1;
    public string[] dialogue2;
    public string[] dialogue3;
    public string[] dialogue4;

    public InspectBox inspectBox;

    public bool interactable;
    public BoxCollider2D boxCollider;
    public int react;
    public CameraController mainCamera;
    public bool checker = false;
    private int progress = 0;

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
                switch (progress)
                {
                    case 0:
                        newInspectBox.lines = dialogue1;
                        progress++;
                        break;
                    case 1:
                        newInspectBox.lines = dialogue2;
                        progress++;
                        break;
                    case 2:
                        newInspectBox.lines = dialogue3;
                        player.extraKeyGotten = true;
                        progress++;
                        checker = true;
                        break;
                    case 3:
                        newInspectBox.lines = dialogue4;
                        break;
                }
                interactable = true;
            }
        }
    }
}
