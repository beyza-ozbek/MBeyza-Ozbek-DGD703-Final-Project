
using UnityEngine;

public class RestartController : MonoBehaviour
{
    public void RestartGame()
    {
        Time.timeScale = 1f;
        JuiceFX.PunchSelected();
        JuiceFX.LoadScene("Game", 0.2f);
    }
}
