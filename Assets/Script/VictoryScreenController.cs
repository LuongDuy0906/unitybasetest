using UnityEngine;

public class VictoryScreenController : MonoBehaviour
{
    [SerializeField] private GameObject victoryScreen;
    [SerializeField] private GameObject gameplayResetButton;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private ThirdPersonCamera gameplayCamera;

    private bool hasWon;

    private void Awake()
    {
        victoryScreen.SetActive(false);
    }

    // Chỉ nối sự kiện này với Door_2 của Room 2 trong scene.
    public void ShowVictory()
    {
        if (hasWon) return;
        hasWon = true;

        player.enabled = false;
        gameplayCamera.enabled = false;
        gameplayResetButton.SetActive(false);
        victoryScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
