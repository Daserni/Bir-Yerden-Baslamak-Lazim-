using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem; // Input System namespace'i eklendi

public class SceneEventManager : MonoBehaviour
{
    public static SceneEventManager Instance;

    [Header("Ending Panels (Bitiş Panelleri)")]
    [SerializeField] GameObject goodEndingPanel;
    [SerializeField] GameObject badEndingPanel;

    [Header("Panel Text Mesh Pro Referansları")]
    [SerializeField] private TMP_Text goodEndingText;
    [SerializeField] private TMP_Text badEndingText;

    [Header("Credits & Final İçerikleri")]
    [TextArea(3, 8)]
    [SerializeField] private string creditsTextContent = "KODLAMA & OYUN TASARIMI\nFatih Şahinoğlu\n\nGÖRSEL & ART\n[Arkadaşının Adı]";

    [TextArea(2, 4)]
    [SerializeField] private string thanksTextContent = "Oynadığınız için teşekkürler!";

    private int completedInteractions = 0;
    private int goodChoiceCount = 0;
    private bool isEndingActive = false;

    void Awake() { Instance = this; }

    // Input Action Asset'indeki 'Quit' eylemi tetiklendiğinde otomatik çalışır
    public void OnQuit(InputValue value)
    {
        // Sadece oyun sonu paneli aktifse Tab tuşunun oyundan çıkmasına izin ver
        if (isEndingActive && value.isPressed)
        {
            Debug.Log("Tab tuşuna basıldı, oyundan çıkılıyor...");
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }

    public void HandleEvent(string eventKey)
    {
        switch (eventKey)
        {
            case "fountain_bad":
            case "runner_bad":
            case "park_bad":
            case "lake_bad":
            case "librarian_bad":
                RegisterInteraction(isGood: false);
                break;

            case "fountain_good":
            case "runner_good":
            case "park_good":
            case "lake_good":
            case "librarian_good":
                RegisterInteraction(isGood: true);
                break;

            default:
                if (eventKey.EndsWith("_good")) RegisterInteraction(isGood: true);
                else if (eventKey.EndsWith("_bad")) RegisterInteraction(isGood: false);
                break;
        }
    }

    void RegisterInteraction(bool isGood)
    {
        completedInteractions++;
        if (isGood) goodChoiceCount++;

        if (completedInteractions >= 4)
        {
            CheckEnding();
        }
    }

    void CheckEnding()
    {
        isEndingActive = true; // Tab çıkışını aktif et

        if (goodChoiceCount >= 3)
        {
            if (goodEndingPanel != null) goodEndingPanel.SetActive(true);
            StartCoroutine(AutoEndingSequence(goodEndingText));
        }
        else
        {
            if (badEndingPanel != null) badEndingPanel.SetActive(true);
            StartCoroutine(AutoEndingSequence(badEndingText));
        }
    }

    IEnumerator AutoEndingSequence(TMP_Text targetText)
    {
        if (targetText == null) yield break;

        yield return new WaitForSeconds(2.0f);

        targetText.text = creditsTextContent;
        yield return new WaitForSeconds(3.5f);

        targetText.text = thanksTextContent + "\n\n<size=70%>[TAB] Tuşuna Basarak Çıkabilirsiniz</size>";
    }
}