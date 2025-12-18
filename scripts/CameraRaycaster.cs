using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.InputSystem;
using Cinemachine; // Wajib ada

[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(AudioSource))] // Otomatis pasang speaker di kamera
public class CameraRaycaster : MonoBehaviour
{
    public static bool isAnimatingUnlock = false;

    [Header("Referensi Komponen")]
    private Camera mainCamera;
    public CinemachineVirtualCamera cinemachineCam;
    private AudioSource audioSource;

    [Header("Pengaturan Foto")]
    public float photoDistance = 100f;
    public RenderTexture captureTexture;
    public AudioClip shutterSoundClip; // <-- MASUKKAN SUARA KAMERA DI SINI

    [Header("Pengaturan Aim (Zoom)")]
    public float defaultFoV = 60f;
    public float zoomFoV = 40f;
    public float zoomSpeed = 10f;

    // Pengunci agar tidak spam foto
    private bool isCurrentlyAiming = false;
    private bool isTakingPhoto = false; 

    [Header("UI & Efek")]
    public Image shutterEffect;
    public float shutterSpeed = 0.3f;
    public CanvasGroup cameraUIGroup;
    public float uiFadeSpeed = 10f;

    [Header("Sistem Eksternal")]
    public UnlockAnimation unlockAnimationScript;

    void Start()
    {
        mainCamera = GetComponent<Camera>();
        audioSource = GetComponent<AudioSource>();

        // PERBAIKAN WARNING KUNING (CS0618)
        if (cinemachineCam == null)
            cinemachineCam = FindFirstObjectByType<CinemachineVirtualCamera>();

        if (cinemachineCam != null)
            cinemachineCam.m_Lens.FieldOfView = defaultFoV;

        if (cameraUIGroup != null) cameraUIGroup.alpha = 0f;
        
        // Setting AudioSource agar aman
        if(audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f; // 2D Sound
        }
    }

    void Update()
    {
        // SYARAT: Aim (Kanan) + Klik Kiri + Tidak Sedang Foto/Animasi
        if (isCurrentlyAiming && !isAnimatingUnlock && !isTakingPhoto && 
            Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(CaptureSequence());
        }
    }

    void LateUpdate()
    {
        if (isAnimatingUnlock)
        {
            if (cameraUIGroup.alpha != 0)
                cameraUIGroup.alpha = Mathf.Lerp(cameraUIGroup.alpha, 0f, Time.deltaTime * uiFadeSpeed);
            return;
        }
        HandleAim();
    }

    void HandleAim()
    {
        bool isAimHeld = (Mouse.current != null) && Mouse.current.rightButton.isPressed;
        isCurrentlyAiming = isAimHeld;

        float targetAlpha = isAimHeld ? 1f : 0f;
        if (cameraUIGroup != null)
            cameraUIGroup.alpha = Mathf.Lerp(cameraUIGroup.alpha, targetAlpha, Time.deltaTime * uiFadeSpeed);

        if (cinemachineCam != null)
        {
            float targetFoV = isAimHeld ? zoomFoV : defaultFoV;
            cinemachineCam.m_Lens.FieldOfView = Mathf.Lerp(cinemachineCam.m_Lens.FieldOfView, targetFoV, Time.deltaTime * zoomSpeed);
        }
    }

    IEnumerator DoShutterEffect()
    {
        if (shutterEffect == null) yield break;
        shutterEffect.color = new Color(1, 1, 1, 1);
        yield return new WaitForSeconds(0.05f); 
        float elapsedTime = 0f;
        while (elapsedTime < shutterSpeed)
        {
            float newAlpha = Mathf.Lerp(1f, 0f, elapsedTime / shutterSpeed);
            shutterEffect.color = new Color(1, 1, 1, newAlpha);
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }
        shutterEffect.color = new Color(1, 1, 1, 0);
    }

    IEnumerator CaptureSequence()
    {
        // 1. KUNCI (Agar tidak double click)
        isTakingPhoto = true;

        // 2. SUARA KAMERA
        if (audioSource != null && shutterSoundClip != null)
        {
            audioSource.PlayOneShot(shutterSoundClip);
        }

        if (captureTexture != null) 
        {
            mainCamera.targetTexture = captureTexture;
            mainCamera.Render();
            mainCamera.targetTexture = null;
            StartCoroutine(DoShutterEffect());

            Texture2D newPhoto = new Texture2D(captureTexture.width, captureTexture.height, TextureFormat.RGB24, false);
            RenderTexture.active = captureTexture;
            newPhoto.ReadPixels(new Rect(0, 0, captureTexture.width, captureTexture.height), 0, 0);
            newPhoto.Apply();
            RenderTexture.active = null;

            Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hitInfo;
            
            // Jeda 0.5 detik agar suara kamera selesai sebelum game Pause (Jurnal)
            yield return new WaitForSecondsRealtime(0.5f);

            if (Physics.Raycast(ray, out hitInfo, photoDistance) &&
                  (hitInfo.collider.CompareTag("Carnivore") || hitInfo.collider.CompareTag("Herbivore")))
            {
                string animalName = hitInfo.collider.gameObject.name;
                bool isNewAnimal = JournalManager.instance.RecordPhotograph(animalName, newPhoto);

                if (isNewAnimal)
                {
                    yield return StartCoroutine(HandleUnlockAnimation(animalName));
                    JournalManager.instance.SpawnPolaroidAnimation(newPhoto);
                }
                else
                {
                    JournalManager.instance.SpawnPolaroidAnimation(newPhoto);
                }
            }
            else
            {
                Destroy(newPhoto);
            }
        }
        
        // BUKA KUNCI
        isTakingPhoto = false;
    }

    IEnumerator HandleUnlockAnimation(string animalName)
    {
        isAnimatingUnlock = true;
        AnimalData data = JournalManager.instance.animalDataMap[animalName];
        yield return StartCoroutine(unlockAnimationScript.StartUnlockSequence(data));
        isAnimatingUnlock = false;
    }
}