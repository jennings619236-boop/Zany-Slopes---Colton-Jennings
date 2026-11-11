using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        // Set MenuScreen scene to index 0 in Build Profiles
        // Set Slope 1 scene to index 1 in Build Profiles
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Exited Game");
    }
}
