using UnityEngine;
using TMPro;

public class MatchModeTextController : MonoBehaviour
{
    private TMP_Text numberText;

    void Start()
    {
        numberText = GetComponent<TMP_Text>();
        UpdateMatchModeText();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameModeChanged += OnGameModeChanged;
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameModeChanged -= OnGameModeChanged;
        }
    }

    private void OnGameModeChanged(GameMode newMode)
    {
        UpdateMatchModeText();
    }

    private void UpdateMatchModeText()
    {
        if (numberText != null)
        {
            GameMode currentMode = GameManager.Instance.CurrentGameMode;
            numberText.text = $"MATCH MODE : {currentMode.ToString().ToUpper()}";
        }
    }
}
