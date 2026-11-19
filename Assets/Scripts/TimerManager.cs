using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TimerManager : MonoBehaviour
{
    // For the Text UI, use TMP_Text
    // Make it public in order to add the Timer and Slope Name GameObjects in Unity Inspector
    public TMP_Text timerText;
    public TMP_Text slopeNumber;

    public GameObject skier;
    private PlayerControls playerControls;

    private float elapsedTime;  // Used to track time
    private bool timerRunning = true;  // Used to stop timer
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        string slope = "SLOPE " + sceneIndex.ToString();
        slopeNumber.text = slope;

        playerControls = skier.GetComponent<PlayerControls>();
    }

    // Update is called once per frame
    void Update()
    {
        // When the hasStarted bool is false, return is executed
        // This kills any other code in the Update() function until the next frame
        if (!playerControls.hasStarted)
        {
            return;
        }
        
        if (timerRunning)  // If timerRunning is true, then do the following
        {
            // Set elapsedTime to current delta time and increment/add to it every second
            elapsedTime += Time.deltaTime;

            // Set minutes to an absolute integer
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);

            // Set seconds to an absolute integer
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            // Set formattedTime to a string using the minutes and seconds integers
            string formattedTime = string.Format(" TIME {0:00}: {1:00}", minutes, seconds);
            timerText.text = formattedTime;  // Set Timer UI text to the formattedTime string (text)
        }
    }

    public void StopTimer()
    {
        timerRunning = false;
    }
}
