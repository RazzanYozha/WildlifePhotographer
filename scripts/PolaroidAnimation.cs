using UnityEngine;
using UnityEngine.UI; 

public class PolaroidAnimation : MonoBehaviour
{
    [Header("Referensi")]
    public Image screenshotDisplay; 

    [Header("Pengaturan Animasi")]
    public Transform target;
    public float previewTime = 1.0f;
    public float moveSpeed = 8f;
    public float rotateSpeed = 200f;

    // --- Variabel Privat ---
    private Texture2D photoTexture;
    private Sprite photoSprite;
    private enum State { Preview, Moving }
    private State currentState;
    private float previewTimer;

    void Start()
    {
        transform.position = new Vector3(Screen.width / 2, Screen.height / 2, 0);
        currentState = State.Preview;
        previewTimer = previewTime;
    }

    // Fungsi ini dipanggil oleh JurnalManager
    public void SetPhoto(Texture2D texture)
    {
        if (screenshotDisplay == null)
        {
            Debug.LogError("Screenshot Display belum di-assign di Inspector PolaroidAnimation!");
            Destroy(texture);
            return;
        }

        photoTexture = texture;
        Rect rect = new Rect(0, 0, texture.width, texture.height);
        Vector2 pivot = new Vector2(0.5f, 0.5f);
        photoSprite = Sprite.Create(texture, rect, pivot);
        
        screenshotDisplay.sprite = photoSprite;
        screenshotDisplay.color = Color.white; 
    }

    // --- FUNGSI UPDATE DENGAN TAMBAHAN 1 BARIS ---
    void Update()
    {
        switch (currentState)
        {
            case State.Preview:
                previewTimer -= Time.deltaTime;
                if (previewTimer <= 0)
                {
                    currentState = State.Moving;
                }
                break;

            case State.Moving:
                if (target == null) return;

                // Jarak bisa kita buat lebih kecil, karena objek akan mengecil
                float distance = Vector3.Distance(transform.position, target.position);
                if (distance < 10f) 
                {
                    Destroy(gameObject); 
                    return;
                }
                
                // 1. Bergerak menuju target (Logika lama)
                transform.position = Vector3.Lerp(transform.position, target.position, moveSpeed * Time.deltaTime);
                
                // 2. Berputar saat bergerak (Logika lama)
                transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);

                // --- INI DIA TAMBAHAN BARUNYA ---
                // 3. Mengecilkan skala (scale down)
                //    Kita gunakan Vector3.zero (skala 0) sebagai target
                transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, moveSpeed * Time.deltaTime);
                
                break;
        }
    }

    // OnDestroy (Tidak ada perubahan)
    void OnDestroy()
    {
        if (photoSprite != null) { Destroy(photoSprite); }
        // if (photoTexture != null) { Destroy(photoTexture); }
    }
}