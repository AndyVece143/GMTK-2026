using UnityEngine;

public class RetryMenu : MonoBehaviour
{
    public LevelLoader loader;

    public void Quit()
    {
        loader.LoadNextLevel("Title");
    }

    public void Restart()
    {
        loader.LoadNextLevel("MainGame");
    }
}
