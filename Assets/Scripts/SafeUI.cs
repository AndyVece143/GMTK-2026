using System.Collections;
using TMPro;
using UnityEngine;

public class SafeUI : MonoBehaviour
{
    public GameObject safe;
    public GameObject door;
    public GameObject textBox;
    public TMP_InputField inputField;
    public float duration;
    public float dooration;
    public float spinSpeed;
    public float dampSpeed;

    private Vector3 safePosition;
    private Vector3 safeEndPosition;

    private Vector3 tBoxPosition;
    private Vector3 tBoxEndPosition;
    private bool doorOpen = false;
    public Player player;
    public CameraController mainCamera;
    public Safe safeInteract;
    public Canvas canvas;
    public GameManager manager;
    public AudioClip keyNoise;
    public AudioClip explosion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas = GetComponent<Canvas>();
        canvas.worldCamera = Camera.main;
        player = Player.FindAnyObjectByType<Player>();
        mainCamera = CameraController.FindAnyObjectByType<CameraController>();
        manager = GameManager.FindAnyObjectByType<GameManager>();
        inputField.characterLimit = 6;
        inputField.Select();
        SetPosition();
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.timer <= 0)
        {
            Destroy(gameObject);
        }
    }

    void SetPosition()
    {
        safePosition = safe.transform.position;

        safe.transform.position = new Vector3(safePosition.x, safePosition.y - 10f, safePosition.z);
        safeEndPosition = safe.transform.position;

        tBoxPosition = textBox.transform.position;
        tBoxEndPosition = new Vector3(tBoxPosition.x, tBoxPosition.y + 3, tBoxPosition.z);
        textBox.transform.position = tBoxEndPosition;
        StartCoroutine(MoveBeginning());
    }

    IEnumerator MoveBeginning()
    {
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;

            float t = 1.0f - Mathf.Exp(-dampSpeed * Time.deltaTime);
            safe.transform.position = Vector3.Lerp(safe.transform.position, safePosition, t);
            yield return null;
        }
    }

    IEnumerator DoorFlying()
    {
        SoundManager.instance.PlaySound(explosion);
        Vector3 doorStartPosition = door.transform.position;
        Vector3 doorEndPosition = new Vector3(door.transform.position.x + 13, door.transform.position.y, door.transform.position.z);

        float time = 0;
        while (time < dooration)
        {
            time += Time.deltaTime;
            //float t = 1.0f - Mathf.Exp(-dampSpeed * Time.deltaTime);
            float t = time / dooration;
            door.transform.position = Vector3.Lerp(doorStartPosition, doorEndPosition, t);
            door.transform.Rotate(Vector3.forward * spinSpeed * Time.deltaTime);
            yield return null;
        }
        player.keyGotten = true;
        StartCoroutine(TextBoxMove());
    }

    IEnumerator TextBoxMove()
    {
        SoundManager.instance.PlaySound(keyNoise);
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = 1.0f - Mathf.Exp(-dampSpeed * Time.deltaTime);
            textBox.transform.position = Vector3.Lerp(textBox.transform.position, tBoxPosition, t);
            yield return null;
        }
        yield return new WaitForSeconds(1);
        StartCoroutine(MoveEnd());
    }

    IEnumerator MoveEnd()
    {
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;

            float t = 1.0f - Mathf.Exp(-dampSpeed * Time.deltaTime);
            safe.transform.position = Vector3.Lerp(safe.transform.position, safeEndPosition, t);
            textBox.transform.position = Vector3.Lerp(textBox.transform.position, tBoxEndPosition, t);
            yield return null;
        }

        player.StartMoving();
        mainCamera.state = mainCamera.initialState;
        safeInteract.interactable = true;
        Destroy(gameObject);
    }

    public void ConfirmButton()
    {
        if (inputField.text == manager.fullCode && doorOpen == false)
        {
            doorOpen = true;
            Debug.Log("YES");
            StartCoroutine(DoorFlying());
        }
        else
        {
            inputField.text = "";
        }
    }

    public void ExitButton()
    {
        StartCoroutine(MoveEnd());
    }
}
