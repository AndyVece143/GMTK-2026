using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LaptopUI : MonoBehaviour
{
    public GameObject laptop;
    public float duration;
    public float dampSpeed;
    private Vector3 laptopStartPosition;
    private Vector3 laptopEndPosition;
    public Player player;
    public CameraController mainCamera;
    public Canvas canvas;

    public Image image;
    public SpikeBall ball;
    public Transform[] spawnPoints;

    public GameObject textBox;
    private Vector3 tBoxPosition;
    private Vector3 tBoxEndPosition;
    private bool beginEnd = false;
    public LaptopPlayer lapPlayer;
    public TextMeshProUGUI codeText;
    public GameManager manager;
    public Laptop laptopInteract;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvas = GetComponent<Canvas>();
        canvas.worldCamera = Camera.main;
        player = Player.FindAnyObjectByType<Player>();
        mainCamera = CameraController.FindAnyObjectByType<CameraController>();
        manager = GameManager.FindAnyObjectByType<GameManager>();
        laptopInteract = Laptop.FindAnyObjectByType<Laptop>();
        codeText.text = "The red code is " + manager.gameCode;
        SetPosition();
        SpawnSpikes();
    }

    // Update is called once per frame
    void Update()
    {
        if (lapPlayer.state == LaptopPlayer.State.Win && beginEnd == false)
        {
            beginEnd = true;
            StartCoroutine(TextBoxMove());
        }

        if (lapPlayer.state == LaptopPlayer.State.Hurt && beginEnd == false)
        {
            beginEnd = true;
            StartCoroutine(Loser());
        }

        if (manager.timer <= 0)
        {
            Destroy(gameObject);
        }
    }

    void SpawnSpikes()
    {
        //for (int i = 0; i < spawnPoints.Length; i++)
        //{
        //    SpikeBall newSpikeBall = Instantiate(ball);
        //    newSpikeBall.transform.position = spawnPoints[i].transform.position;
        //}
    }

    void SetPosition()
    {
        laptopStartPosition = laptop.transform.position;
        laptop.transform.position = new Vector3(laptopStartPosition.x, laptopStartPosition.y - 10f, laptopStartPosition.z);
        laptopEndPosition = laptop.transform.position;

        tBoxPosition = textBox.transform.position;
        tBoxEndPosition = new Vector3(tBoxPosition.x, tBoxPosition.y + 4, tBoxPosition.z);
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
            laptop.transform.position = Vector3.Lerp(laptop.transform.position, laptopStartPosition, t);
            yield return null;
        }
    }

    IEnumerator TextBoxMove()
    {
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            float t = 1.0f - Mathf.Exp(-dampSpeed * Time.deltaTime);
            textBox.transform.position = Vector3.Lerp(textBox.transform.position, tBoxPosition, t);
            yield return null;
        }
        laptopInteract.gameWon = true;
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
            laptop.transform.position = Vector3.Lerp(laptop.transform.position, laptopEndPosition, t);
            textBox.transform.position = Vector3.Lerp(textBox.transform.position, tBoxEndPosition, t);
            yield return null;
        }
        player.StartMoving();
        mainCamera.state = mainCamera.initialState;
        Destroy(gameObject);

    }

    IEnumerator Loser()
    {
        yield return new WaitForSeconds(2);
        StartCoroutine(MoveEnd());
    }
}
