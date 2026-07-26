using System.Collections;
using UnityEngine;

public class EpilogueManager : MonoBehaviour
{
    public SoloBigDialogue neutralEnding;
    public SoloBigDialogue goodEnding;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Cutscene());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Cutscene()
    {
        yield return new WaitForSeconds(1);
        switch (StaticData.usbStick)
        {
            case true:
                SoloBigDialogue newDialogue = Instantiate(goodEnding);
                break;
            case false:
                SoloBigDialogue newerDialogue = Instantiate(neutralEnding);
                break;
        }
    }
}
