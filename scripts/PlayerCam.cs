using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // <-- 1. WAJIB ditambahkan

public class PlayerCam : MonoBehaviour
{
    public float sensX;
    public float sensY;

    public Transform orientation;

    float xRotation;
    float yRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // --- AWAL PERBAIKAN ---

        // 2. Pastikan ada mouse yang terhubung
        if (Mouse.current == null) return;

        // 3. Dapatkan input 'delta' (perubahan posisi) dari mouse
        Vector2 mouseInput = Mouse.current.delta.ReadValue();
        
        // 4. Hitung pergerakan mouse
        // 'delta' sudah frame-rate independent, jadi HAPUS Time.deltaTime
        // Kita kalikan 0.01f agar nilai sensitivitas di Inspector tidak perlu terlalu kecil
        float mouseX = mouseInput.x * sensX * 0.01f;
        float mouseY = mouseInput.y * sensY * 0.01f;

        // 5. Perbaikan Logika Rotasi (Sebelumnya tertukar)
        // mouseX (input horizontal) harus memengaruhi yRotation (rotasi horizontal/yaw)
        // mouseY (input vertikal) harus memengaruhi xRotation (rotasi vertikal/pitch)
        
        yRotation += mouseX; // Input horizontal untuk rotasi Y
        xRotation -= mouseY; // Input vertikal untuk rotasi X
        
        // Clamp rotasi vertikal (X) agar tidak terbalik
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        
        // Terapkan rotasi
        // xRotation (vertikal) ke kamera
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        // yRotation (horizontal) ke orientasi/player
        orientation.localRotation = Quaternion.Euler(0f, yRotation, 0f);

        // --- AKHIR PERBAIKAN ---
    }
}