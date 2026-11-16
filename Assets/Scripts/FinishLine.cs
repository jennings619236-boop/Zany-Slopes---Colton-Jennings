using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    public TimerManager timerHud;
    public GameObject skier;
    private PlayerControls playerControls;

    public GameObject finishPanel;

    public AudioClip victory;
    public AudioClip cheer;
    private AudioSource audioSource;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();

        finishPanel.SetActive(false);
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Stop player movement on collision
        playerControls.inputEnabled = false;

        // Call StopTimer() function from timerScript
        timerHud.StopTimer();

        // Enable the "LEVEL CLEAR" message, making it appear on-screen
        finishPanel.SetActive(true);

        // Plays victory sound effect if not already playing
        if (audioSource.isPlaying == false)
        {
            audioSource.PlayOneShot(victory);
            audioSource.PlayOneShot(cheer);
        }

        // Invoke a method with a delay
        Invoke("LoadNextScene", 3f);
    }

    void LoadNextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
