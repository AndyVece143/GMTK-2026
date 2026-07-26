using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public LevelLoader loader;
    public BoxCollider2D boxCollider;
    public Player player;
    public string[] dialogue;
    public InspectBox inspectBox;
    public bool interactable;
    public CameraController mainCamera;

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
                mainCamera.state = CameraController.State.StayStill;
                player.StopMoving(1);

                switch (player.keyGotten)
                {
                    case true:
                        loader.LoadNextLevel("Epilogue");
                        break;
                    case false:
                        InspectBox newInspectBox = Instantiate(inspectBox);
                        newInspectBox.lines = dialogue;
                        break;
                }
                interactable = true;
            }
        }
    }
}
