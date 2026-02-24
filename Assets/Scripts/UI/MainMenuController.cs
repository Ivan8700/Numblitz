using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameModePanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button exactModeButton;
    [SerializeField] private Button efficiencyModeButton;
    [SerializeField] private Button backFromModeButton;
    [SerializeField] private Button backFromCreditsButton;

    private void Start()
    {
        if (startButton != null)
            startButton.onClick.AddListener(OnStartClicked);
        
        if (creditsButton != null)
            creditsButton.onClick.AddListener(OnCreditsClicked);
        
        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitClicked);
        
        if (exactModeButton != null)
            exactModeButton.onClick.AddListener(OnExactModeClicked);
        
        if (efficiencyModeButton != null)
            efficiencyModeButton.onClick.AddListener(OnEfficiencyModeClicked);
        
        if (backFromModeButton != null)
            backFromModeButton.onClick.AddListener(OnBackClicked);
        
        if (backFromCreditsButton != null)
            backFromCreditsButton.onClick.AddListener(OnBackClicked);

        ShowMainMenu();
    }

    // Panel helpers
    private void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (gameModePanel != null) gameModePanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    private void ShowGameModePanel()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gameModePanel != null) gameModePanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    private void ShowCreditsPanel()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gameModePanel != null) gameModePanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    // Button onClick handlers
    private void OnStartClicked()
    {
        ShowGameModePanel();
    }

    private void OnCreditsClicked()
    {
        ShowCreditsPanel();
    }

    private void OnExitClicked()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    private void OnExactModeClicked()
    {
        GameSettings.SelectedGameMode = GameMode.Exact;
        LoadGameScene();
    }

    private void OnEfficiencyModeClicked()
    {
        GameSettings.SelectedGameMode = GameMode.Efficiency;
        LoadGameScene();
    }

    private void OnBackClicked()
    {
        ShowMainMenu();
    }

    private void LoadGameScene()
    {
        SceneManager.LoadScene(SceneNames.MainScene);
    }
}
