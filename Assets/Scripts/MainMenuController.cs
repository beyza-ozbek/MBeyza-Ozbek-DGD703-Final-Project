
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        JuiceFX.PunchSelected();
        JuiceFX.LoadScene("MainMenu", 0.2f);
    }
}
