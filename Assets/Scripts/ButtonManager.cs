using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    // various button functions to be pressed
    public void TitleScreen()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void Objective()
    {
        SceneManager.LoadScene("Goal");
    }

    public void CreditScreen()
    {
        SceneManager.LoadScene("CreditScreen");
    }

    public void SampleScene()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void Controls()
    {
        SceneManager.LoadScene("Controls");
    }

    public void ControlsKeyboardMouse()
    {
        SceneManager.LoadScene("Controls_KeyboardMouse");
    }

    public void ControlsController()
    {
        SceneManager.LoadScene("Controls_Controller");
    }

    public void PlayGame()
    {
        //SceneManager.LoadScene("Level");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
