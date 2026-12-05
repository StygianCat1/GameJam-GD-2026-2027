using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    public GameObject container;

    private void OnEnable()
    {
        Cursor.visible = true;
        Time.timeScale = 0;
    }

    public void ResumeButton()
    {
       Time.timeScale = 1;
       Cursor.visible = false;
       gameObject.SetActive(false);
    }

    public void MainMenuButton()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}
