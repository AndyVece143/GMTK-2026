using UnityEngine;

public class SwingingLight : MonoBehaviour
{
    public float speed;
    public float targetAngle1;
    public float targetAngle2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float wave = (Mathf.Sin(Time.time * speed) + 1.0f) / 2f;

        float currentAngle = Mathf.LerpAngle(targetAngle1, targetAngle2, wave);
        transform.rotation = Quaternion.Euler(0, 0, currentAngle);
    }
}
