using UnityEngine;

public class GameManager : MonoBehaviour
{
    public string progressCode;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateProgressCode();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void GenerateProgressCode()
    {
        int a = Random.Range(0, 10);
        int b = Random.Range(0, 10);

        progressCode = "" + a + "" + b;
        Debug.Log(progressCode);
    }
}
