using UnityEngine;
using System.Collections.Generic; // Dibutuhkan untuk List dan Dictionary

/*
 * ===============================================================
 * DEFINISI CLASS ANIMALDATA
 * ===============================================================
 */
[System.Serializable]
public class AnimalData
{
    public string animalName;
    
    [Header("Halaman Kiri (Info)")]
    public Sprite officialSprite;
    public Sprite silhouetteSprite;
    
    [TextArea(3, 10)]
    public string description;

    [Header("Halaman Kanan (Foto)")]
    [System.NonSerialized]
    public List<Texture2D> takenPhotos = new List<Texture2D>();
}


/*
 * ===============================================================
 * SCRIPT UTAMA JURNAL MANAGER
 * ===============================================================
 */
public class JournalManager : MonoBehaviour
{
    // --- Bagian Singleton ---
    public static JournalManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // --- Akhir Bagian Singleton ---

    [Header("Database Hewan")]
    public List<AnimalData> allAnimalData = new List<AnimalData>();

    [Header("Referensi Animasi Polaroid")]
    public GameObject polaroidPrefab;
    public Transform journalIconTarget;
    public Transform canvasTransform;

    // Dictionary untuk akses cepat (publik agar bisa diakses script lain)
    public Dictionary<string, AnimalData> animalDataMap = new Dictionary<string, AnimalData>();

    void Start()
    {
        // Mengisi Dictionary saat game dimulai
        foreach (AnimalData data in allAnimalData)
        {
            if (!animalDataMap.ContainsKey(data.animalName))
            {
                animalDataMap.Add(data.animalName, data);
            }
            data.takenPhotos.Clear(); // Pastikan list kosong saat mulai
        }
    }

    /// <summary>
    /// Dipanggil oleh CameraRaycaster.cs.
    /// Menyimpan foto dan melaporkan apakah ini hewan baru.
    /// </summary>
    /// <returns>True jika ini foto pertama, False jika duplikat.</returns>
    public bool RecordPhotograph(string animalName, Texture2D newPhoto)
    {
        // Cek apakah hewan ini terdaftar di database
        if (animalDataMap.ContainsKey(animalName))
        {
            // 1. Cek apakah ini foto pertama (SEBELUM kita menambahkannya)
            bool isFirstTime = (animalDataMap[animalName].takenPhotos.Count == 0);

            // 2. Selalu simpan foto baru ke dalam List
            animalDataMap[animalName].takenPhotos.Add(newPhoto);

            Debug.Log("Foto baru disimpan untuk: " + animalName + 
                      ". Total foto: " + animalDataMap[animalName].takenPhotos.Count);
            
            // (Pemanggilan SpawnPolaroidAnimation() dihapus dari sini)

            // 3. Kembalikan status (baru atau tidak)
            return isFirstTime;
        }
        else
        {
            // Jika hewan tidak ada di database
            Debug.LogWarning("Mencoba memotret hewan yang tidak ada di database: " + animalName);
            
            // Hapus foto yang baru diambil agar tidak boros memori
            Destroy(newPhoto);
            
            // Kembalikan 'false' karena ini bukan penemuan baru
            return false;
        }
    }

    /// <summary>
    /// Fungsi ini TIDAK BERUBAH.
    /// Sekarang dipanggil oleh CameraRaycaster (bukan RecordPhotograph)
    /// </summary>
    public void SpawnPolaroidAnimation(Texture2D photoToShow)
    {
        if (polaroidPrefab == null || journalIconTarget == null || canvasTransform == null)
        {
            Debug.LogWarning("Prefab/Target untuk animasi polaroid belum di-set di JournalManager!");
            return;
        }

        GameObject newPolaroid = Instantiate(polaroidPrefab, canvasTransform);
        PolaroidAnimation animScript = newPolaroid.GetComponent<PolaroidAnimation>();
        
        if (animScript != null)
        {
            animScript.SetPhoto(photoToShow);
            animScript.target = journalIconTarget;
        }
        else
        {
            Debug.LogError("Prefab Polaroid tidak memiliki script 'PolaroidAnimation.cs'!");
        }
    }
}