using System.Collections;
using UnityEngine;

public class SceneEventManager : MonoBehaviour
{
    public static SceneEventManager Instance;

    [Header("UI & Fade")]
    [SerializeField] CanvasGroup fadeCanvasGroup;
    [SerializeField] float fadeDuration = 0.8f;

    [Header("Fıskiye Bölgesi Objeleri")]
    [SerializeField] GameObject[] fountainTrashObjects;

    [Header("Koşu Parkuru Objeleri")]
    [SerializeField] GameObject[] runnerTrashObjects;

    [Header("Çocuk Park Objeleri")]
    [SerializeField] GameObject[] parkTrashObjects;

    [Header("Göl Objeleri")]
    [SerializeField] GameObject[] lakeTrashObjects;

    [Header("Selfie kızın animasyon bileşeni")]
    [SerializeField] Animator girlAnimator;

    void Awake() { Instance = this; }

    // DialogueManager diyalog bittiğinde bu genel metodu çağırır
    public void HandleEvent(string eventKey)
    {
        switch (eventKey)
        {
            case "fountain_bad":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(fountainTrashObjects, true);
                }));
                break;

            case "runner_bad":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(runnerTrashObjects, true);
                }));
                break;

            case "park_bad":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(parkTrashObjects, true);
                }));
                break;

            case "lake_bad":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(lakeTrashObjects, true);
                }));
                break;

            case "fountain_good":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(fountainTrashObjects, false);
                    if (girlAnimator != null) girlAnimator.SetTrigger("selfie"); // Kızın olacağı yere göre konulacak
                }));
                break;

            case "runner_good":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(runnerTrashObjects, false);
                }));
                break;

            case "park_good":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(parkTrashObjects, false);
                }));
                break;

            case "lake_good":
                StartCoroutine(FadeRoutine(() => {
                    SetObjectsActive(lakeTrashObjects, false);
                }));
                break;
        }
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

        // 2. Ekran tam siyahken istenen aksiyonu çalıştır (Çöp açma, animasyon vb.)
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