using UnityEngine;

public class CoolDrinks : MonoBehaviour
{
    public Player player;
    public string[] redDrink;
    public string[] blueDrink;
    public string[] greenDrink;
    public string[] ohhSoFull;
    public int drinkFlavor;
    public InspectBox inspectBox;
    public GameManager manager;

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
        manager = GameManager.FindAnyObjectByType<GameManager>();
        interactable = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (player.drink == true)
        {
            checker = true;
        }
        if (boxCollider.IsTouching(player.boxCollider))
        {
            if (Input.GetKeyDown(KeyCode.Space) && interactable == true && player.state != Player.State.NoMove)
            {
                interactable = false;
                player.inspectIcon.enabled = false;
                mainCamera.state = CameraController.State.StayStill;
                player.StopMoving(react);
                InspectBox newInspectBox = Instantiate(inspectBox);

                if (player.drink == false)
                {
                    //newInspectBox.lines = getCabinetKey;
                    //player.toolProgress++;
                    //checker = true;
                    switch (drinkFlavor)
                    {
                        case 0:
                            newInspectBox.lines = redDrink;
                            player.speed *= 2;
                            player.anim.speed = 2f;
                            break;
                        case 1:
                            newInspectBox.lines = blueDrink;
                            player.speed /= 2;
                            player.anim.speed = 0.5f;
                            break;
                        case 2:
                            newInspectBox.lines = greenDrink;
                            manager.timerRate = 0.5f;
                            break;
                    }
                    player.drink = true;
                    checker = true;
                }
                else
                {
                    newInspectBox.lines = ohhSoFull;
                }
                interactable = true;
            }
        }
    }
}
