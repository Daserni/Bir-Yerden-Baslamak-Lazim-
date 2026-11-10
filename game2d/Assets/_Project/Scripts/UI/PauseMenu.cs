using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject settingsPanel;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    void Update()
    {
        // New Input System ile Esc (Pause) tuşunu dinle
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Eğer Ayarlar paneli açıksa Esc'ye basınca direkt Ayarlar'ı kapatıp Pause'a dön
            if (settingsPanel != null && settingsPanel.activeSelf)
            {
                CloseSettings();
            }
            else
            {
                TogglePause();
            }
        }
    }

    public void TogglePause()
    {
        // Diyalog açıkken Pause menüsü açılmaz
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsOpen) return;

        bool newState = !GameManager.Instance.IsPaused;
        GameManager.Instance.SetPaused(newState);

        if (pausePanel != null) pausePanel.SetActive(newState);
        if (!newState && settingsPanel != null) settingsPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        GameManager.Instance.SetPaused(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    // Ayarlar Butonu basılınca
    public void OpenSettings()
    {
        if (pausePanel != null) pausePanel.SetActive(false);     // Pause'u gizle
        if (settingsPanel != null) settingsPanel.SetActive(true); // Settings'i aç
    }

    // Settings panelindeki 'Kapat/Geri' Butonu basılınca
    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false); // Settings'i gizle
        if (pausePanel != null) pausePanel.SetActive(true);       // Pause'u geri aç
    }

    public void QuitGame()
    {
        Time.timeScale = 1f; // Oyunu dondurduysak zaman akışını normale döndürmek şart!
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}