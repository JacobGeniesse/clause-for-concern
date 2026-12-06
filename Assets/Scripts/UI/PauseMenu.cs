using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private GameObject settingsCanvas;
    [SerializeField] private GameObject controlSettings;
    [SerializeField] private GameObject volumeSettings;
    [SerializeField] private GameObject cameraSettings;

    [SerializeField] private GameObject quitPanel;

    [SerializeField] private GameObject keyboardBindings;
    [SerializeField] private GameObject controllerBindings;

    private void Start()
    {
        ResetPauseMenu();
    }

    public void ResetPauseMenu()
    {
        // Make the pause menu canvas active first
        pauseCanvas.SetActive(true);
        settingsCanvas.SetActive(false);
        controlSettings.SetActive(false);
        volumeSettings.SetActive(false);
        cameraSettings.SetActive(false);

        quitPanel.SetActive(false);

        // Make the keyboard bindings active first (can probably make this so whichever is first depends on what control option the player is using)
        keyboardBindings.SetActive(true);
        controllerBindings.SetActive(false);
    }
}
