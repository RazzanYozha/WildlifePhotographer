using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class UnlockAnimation : MonoBehaviour
{
    [Header("Components")]
    public CanvasGroup panelCanvasGroup;
    public Image starburstImage;
    public Image animalImage;
    public TextMeshProUGUI headerText;
    public TextMeshProUGUI animalNameText;

    [Header("Audio Settings")]
    public AudioClip unlockSoundClip; // <-- MASUKKAN SUARA UNLOCK DI SINI
    private AudioSource audioSource;

    [Header("Animation Settings")]
    public float fadeInTime = 0.3f;
    public float holdTime = 2.5f; 
    public float fadeOutTime = 0.2f;
    public float rotateSpeed = 120f;
    
    private bool isRotating = false;

    void Awake()
    {
        if (panelCanvasGroup == null)
            panelCanvasGroup = GetComponent<CanvasGroup>();

        audioSource = GetComponent<AudioSource>();
        if(audioSource != null)
        {
            // WAJIB: Agar suara tembus saat game Pause
            audioSource.ignoreListenerPause = true; 
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f; // 2D Sound
        }
    }

    void Update()
    {
        if (isRotating)
        {
            // Pakai unscaledDeltaTime agar animasi jalan pas Pause
            starburstImage.transform.Rotate(0, 0, rotateSpeed * Time.unscaledDeltaTime);
        }
    }

    public IEnumerator StartUnlockSequence(AnimalData animal)
    {
        headerText.text = "New Animal Unlocked!";
        animalNameText.text = animal.animalName; 
        animalImage.sprite = animal.officialSprite; 
        animalImage.color = Color.black; 
        panelCanvasGroup.alpha = 0;

        // MAINKAN SUARA
        if (audioSource != null)
        {
            // Priority: Clip di Inspector > Clip di AudioSource
            if (unlockSoundClip != null) 
                audioSource.clip = unlockSoundClip;
            
            if (audioSource.clip != null)
                audioSource.Play();
        }
        
        yield return StartCoroutine(FadeCanvasGroup(panelCanvasGroup, 0, 1, fadeInTime));

        isRotating = true;
        StartCoroutine(FadeAnimalImage()); 
        
        yield return new WaitForSecondsRealtime(holdTime);

        isRotating = false;

        yield return StartCoroutine(FadeCanvasGroup(panelCanvasGroup, 1, 0, fadeOutTime));
    }

    IEnumerator FadeAnimalImage()
    {
        float t = 0;
        float fadeDuration = holdTime; 
        while(t < fadeDuration)
        {
            float progress = t / fadeDuration;
            animalImage.color = Color.Lerp(Color.black, Color.white, Mathf.SmoothStep(0f, 1f, progress));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        animalImage.color = Color.white;
    }
    
    IEnumerator FadeCanvasGroup(CanvasGroup cg, float start, float end, float duration)
    {
        float t = 0;
        while(t < duration)
        {
            cg.alpha = Mathf.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t / duration));
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        cg.alpha = end;
    }
}