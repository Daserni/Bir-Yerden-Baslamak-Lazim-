using System.Collections;
using TMPro;
using UnityEngine;

public class SceneEventManager : MonoBehaviour
{
    public static SceneEventManager Instance;

    [Header("UI & Fade")]
    [SerializeField] CanvasGroup fadeCanvasGroup;
    [SerializeField] float fadeDuration = 0.8f;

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


    [Header("Fıskiye Bölgesi Objeleri")]
    [SerializeField] GameObject[] fountainTrashObjects;

    [Header("Koşu Parkuru Objeleri")]
    [SerializeField] GameObject[] runnerTrashObjects;

    [Header("Çocuk Park Objeleri")]
    [SerializeField] GameObject[] parkTrashObjects;

    [Header("Göl Objeleri")]
    [SerializeField] GameObject[] lakeTrashObjects;


    // Seçim ve ilerleme takibi
    private int completedInteractions = 0;
    private int goodChoiceCount = 0;

    void Awake() { Instance = this; }

    public void HandleEvent(string eventKey)
    {
        switch (eventKey)
        {
            // BAD DURUMLAR: Çöpler kalır (dokunulmaz)
            case "fountain_bad":
                StartCoroutine(FadeRoutine(() => {
                    RegisterInteraction(isGood: false);
                }));
                break;

            case "runner_bad":
                StartCoroutine(FadeRoutine(() => {
                    RegisterInteraction(isGood: false);
                }));
                break;

            case "park_bad":
                StartCoroutine(FadeRoutine(() => {
                    RegisterInteraction(isGood: false);
                }));
                break;

            case "lake_bad":
                StartCoroutine(FadeRoutine(() => {
                    RegisterInteraction(isGood: false);
                }));
                break;

            // GOOD DURUMLAR: Çöpler temizlenir (kapanır)
            case "fountain_good":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(fountainTrashObjects, false); // Çöpleri temizle
                    RegisterInteraction(isGood: true);
                }));
                break;

            case "runner_good":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(runnerTrashObjects, false); // Çöpleri temizle
                    RegisterInteraction(isGood: true);
                }));
                break;

            case "park_good":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(parkTrashObjects, false); // Çöpleri temizle
                    RegisterInteraction(isGood: true);
                }));
                break;

            case "lake_good":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(lakeTrashObjects, false); // Çöpleri temizle
                    RegisterInteraction(isGood: true);
                }));
                break;
        }
    }

    // Etkileşim tamamlandığında sayaçları günceller ve oyunu kontrol eder
    void RegisterInteraction(bool isGood)
    {
        completedInteractions++;
        if (isGood) goodChoiceCount++;

        // 4 bölgenin tamamı bittiğinde sonu tetikle
        if (completedInteractions >= 4)
        {
            CheckEnding();
        }
    }

    void CheckEnding()
    {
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

    // Tam Otomatik Yazı Geçiş Sekansı
    IEnumerator AutoEndingSequence(TMP_Text targetText)
    {
        if (targetText == null) yield break;

        // Metnin CanvasGroup bileşenini al (yoksa otomatik ekler)
        CanvasGroup textGroup = targetText.GetComponent<CanvasGroup>();
        if (textGroup == null) textGroup = targetText.gameObject.AddComponent<CanvasGroup>();

        // 1. İlk Son Yazısı 2 saniye ekranda kalır
        yield return new WaitForSeconds(2.0f);

        // 2. İlk Yazıyı Fade Out Yap
        yield return StartCoroutine(FadeTextGroup(textGroup, 1f, 0f));

        // 3. Yazıyı Credits Olarak Değiştir ve Fade In Yap
        targetText.text = creditsTextContent;
        yield return StartCoroutine(FadeTextGroup(textGroup, 0f, 1f));

        // 4. Credits Yazısı 3.5 saniye ekranda kalır
        yield return new WaitForSeconds(3.5f);

        // 5. Credits Yazısını Fade Out Yap
        yield return StartCoroutine(FadeTextGroup(textGroup, 1f, 0f));

        // 6. Yazıyı Teşekkür Metni Olarak Değiştir ve Fade In Yap
        targetText.text = thanksTextContent;
        yield return StartCoroutine(FadeTextGroup(textGroup, 0f, 1f));
    }

    // Yazının Alpha Değerini Değiştiren Yardımcı Coroutine
    IEnumerator FadeTextGroup(CanvasGroup group, float startAlpha, float endAlpha)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, endAlpha, t / fadeDuration);
            yield return null;
        }
        group.alpha = endAlpha;
    }

    IEnumerator FadeRoutine(System.Action onBlackout)
    {
        fadeCanvasGroup.blocksRaycasts = true; // Kararırken arka plana tıklanmasın

        // 1. Karart
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeCanvasGroup.alpha = t / fadeDuration;
            yield return null;
        }

        // 2. Ekran tam siyahken aksiyonu çalıştır
        onBlackout?.Invoke();

        yield return new WaitForSeconds(0.3f);

        // 3. Ekranı Aç
        t = fadeDuration;
        while (t > 0)
        {
            t -= Time.deltaTime;
            fadeCanvasGroup.alpha = t / fadeDuration;
            yield return null;
        }

        fadeCanvasGroup.alpha = 0;
        fadeCanvasGroup.blocksRaycasts = false; // Ekran açılınca tıklamaları serbest bırak
    }

    void SetObjectsActive(GameObject[] list, bool active)
    {
        if (list == null) return;
        foreach (var obj in list)
        {
            if (obj != null) obj.SetActive(active);
        }
    }
}