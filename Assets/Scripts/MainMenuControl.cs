using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuControl : MonoBehaviour
{
    void Start()
    {
        // ... (empty in the image)
    }

    void Update()
    {
        // ... (empty in the image)
    }

    public void StartGame()
    {
        // Loads the scene with build index 1 (your main game scene).
        SceneManager.LoadScene(1);
    }
}