using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public float timer;
    public TMP_Text timerText;
    public string progressCode;
    public string bookshelfCode;
    public string gameCode;
    public string fullCode;
    public int bookshelfA;
    public int bookshelfB;

    public Player player;
    public AudioClip explosion;
    public bool exploded = false;
    public DoorTransition transition;
    public GameObject retryMenu;
    public float timerRate = 1.0f;
    public AudioSource source;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StaticData.usbStick = false;
        GenerateProgressCode();
        GenerateBookshelfCode();
        GenerateGameCode();
        GenerateFullCode();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= timerRate * Time.deltaTime;
        if (timer < 0)
        {
            timer = 0;
            player.StopMoving(2);
            if (exploded == false)
            {
                exploded = true;
                SoundManager.instance.PlaySound(explosion);
                transition.Explode();
                StartCoroutine(Retry());
            }

        }
        int seconds = (int)timer % 60;
        int minutes = (int)timer / 60;
        timerText.text = "" + string.Format("{0:0}:{1:00}", minutes, seconds);
    }

    void GenerateProgressCode()
    {
        int a = Random.Range(0, 10);
        int b = Random.Range(0, 10);

        progressCode = "" + a + "" + b;
        Debug.Log("Progress code: " + progressCode);
    }

    void GenerateBookshelfCode()
    {
        bookshelfA = Random.Range(0, 10);
        bookshelfB = Random.Range(0, 10);
        bookshelfCode = "" + bookshelfA + "" + bookshelfB;
        Debug.Log("Bookshelf code: " + bookshelfCode);
    }

    void GenerateGameCode()
    {
        int a = Random.Range(0, 10);
        int b = Random.Range(0, 10);

        gameCode = "" + a + "" + b;
        Debug.Log("Game code: " + gameCode);
    }

    void GenerateFullCode()
    {
        fullCode = "" + bookshelfCode + "" + progressCode + "" + gameCode;
        Debug.Log("Full code: " +  fullCode);
    }

    IEnumerator Retry()
    {
        source.Stop();
        yield return new WaitForSeconds(3);
        retryMenu.SetActive(true);
    }
}
