using UnityEngine;
using UnityEngine.SceneManagement;

public class S_GameEndMenu : MonoBehaviour
{
    [SerializeField] public bool hasWon = false;
    
    [SerializeField] public GameObject VictoryScreen;
    [SerializeField] public GameObject DefeatScreen;

    private void OnEnable()
    {
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        if (hasWon)
        {
            VictoryScreen.SetActive(true);
            return;
        }
        DefeatScreen.SetActive(true);
    }

    public void GoBackMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
    
}
