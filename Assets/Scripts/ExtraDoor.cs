using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ExtraDoor : MonoBehaviour
{
    public Player player;
    public CameraController mainCamera;
    public bool toExtraRoom;
    public Transform tpLocation;
    public BoxCollider2D boxCollider;
    public bool interactable;
    public InspectBox inspectBox;
    public string[] dialogue;
    public DoorTransition doorTransition;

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
                player.goIcon.enabled = false;

                switch (player.extraKeyGotten)
                {
                    case true:
                        StartCoroutine(Transition());
                        break;
                    case false:
                        InspectBox newerInspectBox = Instantiate(inspectBox);
                        newerInspectBox.lines = dialogue;
                        break;
                }
                interactable = true;
            }
        }
    }

    IEnumerator Transition()
    {
        doorTransition.BecomeTrans();
        yield return new WaitForSeconds(1.1f);
        player.transform.position = tpLocation.transform.position;

        switch (toExtraRoom)
        {
            case true:
                mainCamera.state = CameraController.State.FollowPlayer2;
                break;
            case false:
                mainCamera.state = CameraController.State.FollowPlayer;
                break;
        }
        yield return new WaitForSeconds(1.4f);
        player.StartMoving();
    }
}
