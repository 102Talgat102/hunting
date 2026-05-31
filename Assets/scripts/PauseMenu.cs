using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;
    public GameObject settingsPanel;
    public GameObject graphicsPanel;

    [Header("Panel Areas")]
    public RectTransform settingsPanelArea;
    public RectTransform graphicsPanelArea;

    [Header("Scripts To Disable On Pause")]
    public MonoBehaviour playerMovementScript;
    public MonoBehaviour cameraLookScript;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    private bool isPaused = false;

    private void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (graphicsPanel != null)
            graphicsPanel.SetActive(false);

        ResumeGame();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }

        if (!isPaused)
            return;

        HandleOutsidePanelClick();
    }

    private void HandleOutsidePanelClick()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        if (EventSystem.current == null)
            return;

        Vector2 mousePos = Input.mousePosition;

        // Закрытие панели графики
        if (graphicsPanel != null && graphicsPanel.activeSelf && graphicsPanelArea != null)
        {
            if (!RectTransformUtility.RectangleContainsScreenPoint(graphicsPanelArea, mousePos, null))
            {
                graphicsPanel.SetActive(false);
                return;
            }
        }

        // Закрытие панели настроек
        if (settingsPanel != null && settingsPanel.activeSelf && settingsPanelArea != null)
        {
            if (!RectTransformUtility.RectangleContainsScreenPoint(settingsPanelArea, mousePos, null))
            {
                settingsPanel.SetActive(false);
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        Time.timeScale = 0f;

        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        if (cameraLookScript != null)
            cameraLookScript.enabled = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        isPaused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (graphicsPanel != null)
            graphicsPanel.SetActive(false);

        Time.timeScale = 1f;

        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        if (cameraLookScript != null)
            cameraLookScript.enabled = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void OpenSettingsPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        if (graphicsPanel != null)
            graphicsPanel.SetActive(false);
    }

    public void CloseSettingsPanel()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void OpenGraphicsPanel()
    {
        if (graphicsPanel != null)
            graphicsPanel.SetActive(true);
    }

    public void CloseGraphicsPanel()
    {
        if (graphicsPanel != null)
            graphicsPanel.SetActive(false);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}