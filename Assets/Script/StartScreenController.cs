using UnityEngine;

[DefaultExecutionOrder(-100)]
public class StartScreenController : MonoBehaviour
{
    [SerializeField] private GameObject startScreen;
    [SerializeField] private GameObject resetButton;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private ThirdPersonCamera gameplayCamera;
    [SerializeField] private MenuCameraRoam menuCamera;
    [SerializeField] private IntroSequence introSequence;

    private Vector3 gameplayCameraPosition;
    private Quaternion gameplayCameraRotation;
    private bool hasStarted;

    private void Awake()
    {
        // Lưu góc đã đặt trong scene trước khi camera chờ di chuyển.
        gameplayCameraPosition = gameplayCamera.transform.position;
        gameplayCameraRotation = gameplayCamera.transform.rotation;

        player.enabled = false;
        gameplayCamera.enabled = false;
        menuCamera.enabled = true;
        startScreen.SetActive(true);
        resetButton.SetActive(false);
        Time.timeScale = 0f;
    }

    public void Play()
    {
        if (hasStarted) return;
        hasStarted = true;

        menuCamera.enabled = false;
        gameplayCamera.transform.SetPositionAndRotation(
            gameplayCameraPosition, gameplayCameraRotation);

        startScreen.SetActive(false);
        if (introSequence != null)
        {
            introSequence.Play(gameplayCamera.transform, BeginGameplay);
        }
        else
        {
            BeginGameplay();
        }
    }

    private void BeginGameplay()
    {
        gameplayCamera.transform.SetPositionAndRotation(
            gameplayCameraPosition, gameplayCameraRotation);
        resetButton.SetActive(true);
        player.enabled = true;
        gameplayCamera.enabled = true;
        Time.timeScale = 1f;
    }
}
