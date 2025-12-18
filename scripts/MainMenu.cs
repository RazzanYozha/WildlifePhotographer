using UnityEngine;
using UnityEngine.UIElements; // Wajib untuk UI Toolkit
using UnityEngine.SceneManagement; // Wajib untuk pindah scene

public class MainMenu : MonoBehaviour
{
    // Referensi ke file UI Document (UXML)
    [SerializeField] private UIDocument mainMenuDocument;

    // Variabel untuk menyimpan tombol
    private Button playButton;
    private Button exitButton;     // Dulu achievements, kita ganti jadi Exit
    private Button settingsButton;

    private void OnEnable()
    {
        // PENTING: Pastikan UIDocument sudah terpasang
        if (mainMenuDocument == null)
            mainMenuDocument = GetComponent<UIDocument>();

        // 1. Ambil Root Element
        VisualElement root = mainMenuDocument.rootVisualElement;

        // 2. Cari Tombol berdasarkan "Name" di UI Builder
        // Pastikan nama di dalam tanda kutip ("...") SAMA PERSIS dengan di UI Builder
        playButton = root.Q<Button>("PlayButton");
        exitButton = root.Q<Button>("ExitButton"); 
        settingsButton = root.Q<Button>("SettingsButton");

        // 3. Sambungkan Fungsi ke Tombol (Event Listener)
        if (playButton != null)
            playButton.clicked += PlayGame; // Saat diklik, jalankan PlayGame
        
        if (exitButton != null)
            exitButton.clicked += QuitGame; // Saat diklik, jalankan QuitGame

        if (settingsButton != null)
            settingsButton.clicked += ShowSettingsMenu;
    }

    // --- FUNGSI LOGIKA ---

    private void PlayGame()
    {
        Debug.Log("Pindah ke Scene Game...");
        // Memuat Scene urutan ke-1 di Build Settings
        SceneManager.LoadScene(1); 
    }

    private void QuitGame()
    {
        Debug.Log("Keluar dari Game!");
        Application.Quit();
    }

    private void ShowSettingsMenu()
    {
        Debug.Log("Masuk ke Settings...");
        // Masukkan logika settings di sini nanti
    }
}