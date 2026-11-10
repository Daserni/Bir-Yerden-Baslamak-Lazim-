using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Paneller")]
    [SerializeField] private GameObject creditsPanel;

    [Header("Oynanış Sahnesi Adı")]
    [SerializeField] private string gameplaySceneName = "SampleScene"; // Asıl oyun sahnenin tam adı

    public void StartGame()
    {
        GameState.Reset();
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan çıkılıyor...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}