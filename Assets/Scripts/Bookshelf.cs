using UnityEngine;

public class Bookshelf : MonoBehaviour
{
    public Player player;
    public string[] firstTimeRead;
    public string[] secondTimeRead;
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

                if (checker == false)
                {
                    firstTimeRead[3] = "'" + FunHints(manager.bookshelfA) + "'";
                    firstTimeRead[5] = "'" + FunHints(manager.bookshelfB) + "'";
                    newInspectBox.lines = firstTimeRead;
                    checker = true;
                }
                else
                {
                    secondTimeRead[1] = "'" + FunHints(manager.bookshelfA) + "'";
                    secondTimeRead[3] = "'" + FunHints(manager.bookshelfB) + "'";
                    newInspectBox.lines = secondTimeRead;
                }
                interactable = true;
            }
        }
    }

    string FunHints(int i)
    {
        switch (i)
        {
            case 0:
                return "Do not divide by this number! You will destroy the concept of math!";
            case 1:
                return "How many pieces are there in that very popular pirate manga with the stretchy guy?";
            case 2:
                return "I'm making a piece sign with my hand, how many fingers are up?";
            case 3:
                return "Scrooge got visited by a bunch of spooky ghosts. How many visited him?";
            case 4:
                return "This fantastic group of people have how many members? Say that again...";
            case 5:
                return "Fist bumping is lame, let's do something high with our hands.";
            case 6:
                return "Finally, I'm dead. How many feet underground will I be buried?";
            case 7:
                return "You know what a fortnight is, right? What's half a fortnight?";
            case 8:
                return "How many planets are in the solar system? Not counting Pluto, we hate that guy.";
            case 9:
                return "How many awesome words are in this cool sentence?";
            default:
                return "There are no numbers";
        }
    }
}
