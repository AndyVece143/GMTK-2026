using UnityEngine;

public class Laptop : MonoBehaviour
{
    public Player player;
    public string[] dialogue;
    public InspectBox inspectBox;

    public bool interactable;
    public BoxCollider2D boxCollider;
    public int react;
    public CameraController mainCamera;

    public LaptopUI laptopUI;
    public bool gameWon = false;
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

                switch (gameWon)
                {
                    case false:
                        LaptopUI gaming = Instantiate(laptopUI);
                        break;

                    case true:
                        dialogue[0] = "The game said that the red code is " + manager.gameCode + ".";
                        InspectBox newInspectBox = Instantiate(inspectBox);
                        newInspectBox.lines = dialogue;
                        break;
                
                }


                interactable = true;
            }
        }
    }
}
