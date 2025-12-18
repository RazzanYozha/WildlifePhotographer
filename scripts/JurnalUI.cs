using UnityEngine;
using UnityEngine.UI;
using TMPro; // Hapus ini jika Anda menggunakan Text UI biasa
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal; // Untuk Blur (jika Anda putuskan pakai lagi)
using System.Collections;
using UnityEngine.InputSystem; // <-- Menggunakan Sistem Input Baru

public class JurnalUI : MonoBehaviour
{
    [Header("Referensi Panel & Kontrol")]
    public GameObject journalPanel;
    public FirstPersonMovement playerMovement;
    public FirstPersonLook playerLook;
    public GameObject journalIconTarget; // <-- Referensi baru untuk ikon jurnal

    [Header("Efek Latar Belakang")]
    public CanvasGroup dimmerPanelGroup; // (Drag Dimmer_Panel ke sini)
    
    // (Anda bisa menghapus referensi blur jika sudah tidak dipakai)
    public Volume postProcessVolume; 
    private DepthOfField dof;

    [Header("Navigasi Utama")]
    public Button backButton;
    public Button nextAnimalButton;
    public Button prevAnimalButton;

    [Header("Panel Kiri (Info)")]
    public TextMeshProUGUI animalNameText; 
    public Image animalDisplayImage;
    public TextMeshProUGUI descriptionText;

    [Header("Panel Kanan (Galeri)")]
    public GameObject unlockedPhotoGallery;
    public GameObject lockedDisplay;
    
    [Header("Galeri Terbuka")]
    public Image photoDisplayImage;
    public TextMeshProUGUI photoCounterText;
    public Button nextPhotoButton;
    public Button prevPhotoButton;

    // --- Variabel State ---
    private List<AnimalData> database;
    private int currentAnimalIndex = 0;
    private int currentPhotoIndex = 0;
    private bool isJournalOpen = false;
    private List<Sprite> createdSprites = new List<Sprite>();

    void Start()
    {
        database = JournalManager.instance.allAnimalData;
        
        // Setup Blur (jika ada)
        if (postProcessVolume != null)
        {
            postProcessVolume.profile.TryGet(out dof);
        }

        // Matikan panel saat mulai
        journalPanel.SetActive(false);

        // Matikan dimmer saat mulai
        if (dimmerPanelGroup != null)
        {
            dimmerPanelGroup.alpha = 0f;
        }

        // Tambahkan Listener ke semua tombol
        backButton.onClick.AddListener(CloseJournal);
        nextAnimalButton.onClick.AddListener(NextAnimal);
        prevAnimalButton.onClick.AddListener(PreviousAnimal);
        nextPhotoButton.onClick.AddListener(NextPhoto);
        prevPhotoButton.onClick.AddListener(PreviousPhoto);

        SetPlayerControls(true);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Tambahkan '&& !CameraRaycaster.isAnimatingUnlock'
        if (Keyboard.current.jKey.wasPressedThisFrame && !CameraRaycaster.isAnimatingUnlock)
        {
            if (isJournalOpen)
                CloseJournal();
            else
                OpenJournal();
        }

        // (Biarkan cek 'Escape' seperti apa adanya)
        if (isJournalOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseJournal();
        }
    }

    void OpenJournal()
    {
        isJournalOpen = true;
        journalPanel.SetActive(true);
        if (journalIconTarget != null) journalIconTarget.SetActive(false); // <-- SEMBUNYIKAN IKON

        SetPlayerControls(false);
        StartCoroutine(SetDimmer(true));
        // StartCoroutine(SetBlur(true)); // (Biarkan ini jika Anda masih mau coba blur)

        LoadAnimalPage(currentAnimalIndex);
    }

    void CloseJournal()
    {
        isJournalOpen = false;
        journalPanel.SetActive(false);
        if (journalIconTarget != null) journalIconTarget.SetActive(true); // <-- MUNCULKAN IKON

        SetPlayerControls(true);
        StartCoroutine(SetDimmer(false));
        // StartCoroutine(SetBlur(false)); // (Biarkan ini jika Anda masih mau coba blur)

        ClearCreatedSprites();
    }

    void SetPlayerControls(bool enabled)
    {
        if (playerMovement != null) playerMovement.enabled = enabled;
        if (playerLook != null) playerLook.enabled = enabled;

        if (enabled)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void LoadAnimalPage(int index)
    {
        currentAnimalIndex = Mathf.Clamp(index, 0, database.Count - 1);
        AnimalData data = database[currentAnimalIndex];
        bool isUnlocked = data.takenPhotos.Count > 0;

        if (isUnlocked)
        {
            animalNameText.text = data.animalName;
            animalDisplayImage.sprite = data.officialSprite;
            animalDisplayImage.color = Color.white;
            descriptionText.text = data.description;
            lockedDisplay.SetActive(false);
            unlockedPhotoGallery.SetActive(true);
            currentPhotoIndex = 0;
            LoadPhotoGallery();
        }
        else
        {
            animalNameText.text = "???";
            animalDisplayImage.sprite = data.silhouetteSprite;
            animalDisplayImage.color = Color.black;
            descriptionText.text = "You have not been capture this animal yet.";
            lockedDisplay.SetActive(true);
            unlockedPhotoGallery.SetActive(false);
        }

        prevAnimalButton.interactable = (currentAnimalIndex > 0);
        nextAnimalButton.interactable = (currentAnimalIndex < database.Count - 1);
    }

    void LoadPhotoGallery()
    {
        ClearCreatedSprites();
        List<Texture2D> photos = database[currentAnimalIndex].takenPhotos;
        if (photos.Count == 0) return; 

        currentPhotoIndex = Mathf.Clamp(currentPhotoIndex, 0, photos.Count - 1);
        Texture2D photoTex = photos[currentPhotoIndex];
        
        Sprite photoSprite = Sprite.Create(photoTex, new Rect(0, 0, photoTex.width, photoTex.height), new Vector2(0.5f, 0.5f));
        createdSprites.Add(photoSprite);

        photoDisplayImage.sprite = photoSprite;
        photoCounterText.text = (currentPhotoIndex + 1) + " / " + photos.Count;
        
        prevPhotoButton.interactable = (currentPhotoIndex > 0);
        nextPhotoButton.interactable = (currentPhotoIndex < photos.Count - 1);
    }

    // --- Fungsi Tombol ---
    void NextAnimal() { LoadAnimalPage(currentAnimalIndex + 1); }
    void PreviousAnimal() { LoadAnimalPage(currentAnimalIndex - 1); }
    void NextPhoto() { if (currentPhotoIndex < database[currentAnimalIndex].takenPhotos.Count - 1) { currentPhotoIndex++; LoadPhotoGallery(); } }
    void PreviousPhoto() { if (currentPhotoIndex > 0) { currentPhotoIndex--; LoadPhotoGallery(); } }

    // --- Manajemen Memori ---
    void ClearCreatedSprites()
    {
        foreach (Sprite sprite in createdSprites)
        {
            Destroy(sprite);
        }
        createdSprites.Clear();
    }
    
    // --- Logika Dimmer ---
    IEnumerator SetDimmer(bool state)
    {
        if (dimmerPanelGroup == null) yield break;
        float targetAlpha = state ? 0.8f : 0f; // Target 80% hitam
        float currentAlpha = dimmerPanelGroup.alpha;
        float t = 0f;
        while (t < 1)
        {
            t += Time.unscaledDeltaTime * 2f; 
            dimmerPanelGroup.alpha = Mathf.Lerp(currentAlpha, targetAlpha, t);
            yield return null;
        }
        dimmerPanelGroup.alpha = targetAlpha;
    }
    
    // --- Logika Blur (Anda bisa hapus ini jika tidak dipakai) ---
    IEnumerator SetBlur(bool state)
    {
        if (dof == null) yield break; 
        float targetStart = state ? 0.1f : 0f;
        float targetEnd = state ? 5f : 10f;
        float currentStart = dof.gaussianStart.value;
        float currentEnd = dof.gaussianEnd.value;
        float t = 0f;
        while (t < 1)
        {
            t += Time.unscaledDeltaTime * 2f; 
            dof.gaussianStart.value = Mathf.Lerp(currentStart, targetStart, t);
            dof.gaussianEnd.value = Mathf.Lerp(currentEnd, targetEnd, t);
            yield return null;
        }
    }
}