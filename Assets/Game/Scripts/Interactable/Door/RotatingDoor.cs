using System.Collections;
using UnityEngine;

public class RotatingDoor : Door
{
    [Header("Pengaturan Sudut Pintu")]
    // Sudut ketika pintu terbuka
    [SerializeField] private float _openAngle = 90f;
    // Sudut ketika pintu tertutup
    [SerializeField] private float _closedAngle = 0f;

    // Fungsi Coroutine untuk menganimasikan putaran pintu perlahan-lahan
    private IEnumerator RotateDoor(float targetAngle)
    {
        _isAnimating = true;

        // Catat sudut awal pintu saat ini di sumbu Y
        float startAngle = _doorTransform.localEulerAngles.y;
        float time = 0;

        // Lakukan pengulangan selama waktu animasi kurang dari durasi yang ditentukan di class Door
        while (time < _duration)
        {
            // Waktu berjalan maju...
            time = time + Time.deltaTime;

            // Hitung transisi sudut secara mulus (Lerp)
            float angle = Mathf.LerpAngle(startAngle, targetAngle, time / _duration);

            // Putar pintu sesuai perhitungan
            _doorTransform.localRotation = Quaternion.Euler(0f, angle, 0f);

            // Tunggu frame berikutnya
            yield return null;
        }

        // Pastikan di akhir animasi, posisi pintu tepat di sudut target
        _doorTransform.localRotation = Quaternion.Euler(0f, targetAngle, 0f);
        _isAnimating = false;
    }

    public override void Open()
    {
        // Hentikan animasi sebelumnya jika pintu tiba-tiba ditutup saat sedang membuka
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }

        // Mulai animasi memutar ke sudut terbuka
        _animatingDoorCoroutine = StartCoroutine(RotateDoor(_openAngle));

        // Tetap jalankan aturan dasar dari class Door (ubah status _isOpen menjadi true)
        base.Open();
    }

    public override void Close()
    {
        // Hentikan animasi sebelumnya
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }

        // Mulai animasi memutar ke sudut tertutup
        _animatingDoorCoroutine = StartCoroutine(RotateDoor(_closedAngle));

        // Tetap jalankan aturan dasar dari class Door
        base.Close();
    }
}