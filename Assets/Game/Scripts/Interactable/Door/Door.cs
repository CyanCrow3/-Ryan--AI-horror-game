using UnityEngine;
using UnityEngine.Events; // Wajib ditambahkan agar UnityEvent bisa terbaca

public class Door : MonoBehaviour, IInteractable
{
    [Header("Identitas Pintu")]
    [SerializeField] protected string _name;

    [Header("Komponen Pintu")]
    // Transform digunakan untuk menggeser posisi atau memutar pintu
    [SerializeField] protected Transform _doorTransform;
    // Durasi animasi membuka dan menutup pintu
    [SerializeField] protected float _duration = 1f;

    [Header("Sistem Kunci")]
    // Menentukan apakah pintu dikunci atau tidak
    [SerializeField] protected bool _isLocked;
    // Menentukan id kunci untuk membuka pintu
    [SerializeField] protected string _keyID;

    // Variable untuk menyimpan coroutine yang sedang berjalan
    protected Coroutine _animatingDoorCoroutine;

    // Status pintu saat ini
    protected bool _isAnimating;
    protected bool _isOpen;

    // Event yang bisa diatur lewat Inspector Unity
    public UnityEvent OnDoorOpen;
    public UnityEvent OnDoorClose;

    // Properties
    public string Name => _name;
    public bool IsAnimating => _isAnimating;

    [ContextMenu("Interact Door")]
    public void Interact()
    {
        // Sebagai sakelar: Jika terbuka maka tutup, jika tertutup maka buka
        if (_isOpen == true)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    // Function virtual agar bisa dimodifikasi oleh class anaknya
    public virtual void Open()
    {
        _isOpen = true;
        OnDoorOpen?.Invoke(); // Memanggil event
        Debug.Log(Name + " sedang membuka...");
    }

    // Function virtual agar bisa dimodifikasi oleh class anaknya
    public virtual void Close()
    {
        _isOpen = false;
        OnDoorClose?.Invoke(); // Memanggil event
        Debug.Log(Name + " sedang menutup...");
    }
}