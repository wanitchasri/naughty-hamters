using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CountdownTimer : MonoBehaviour
{
    // Level you want to load
    public string levelToLoad;
    // Set the time here and set to private to make cannot change the time in the game
    private float timer = 5f;
    // Need to use "using UnityEngine.UI" to make text in the scene counting (Sync text in the scene with the script)
    private Text timerSeconds;

    void Start()
    {
        // Sync text in the scene with the script
        timerSeconds = GetComponent<Text>();
    }

    void Update()
    {
        // Set this to countdown the time
        timer -= Time.deltaTime;
        // "f0" = 10, "f1" = 10.0, "f2" = 10.00
        timerSeconds.text = timer.ToString("f0");
        // if time is over then change the scene
        if (timer <= 0)
        {
            //Application.LoadLevel(levelToLoad);
            SceneManager.LoadScene(levelToLoad);
        }
    }
}
