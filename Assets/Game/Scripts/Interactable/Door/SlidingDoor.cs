using System.Collections;
using UnityEngine;

public class SlidingDoor : Door
{
    [Header("Pengaturan Posisi Pintu")]
    // Posisi X, Y, Z ketika pintu terbuka
    [SerializeField] private Vector3 _openPosition;
    // Posisi X, Y, Z ketika pintu tertutup
    [SerializeField] private Vector3 _closedPosition;

    // Fungsi Coroutine untuk menganimasikan pergeseran pintu perlahan-lahan
    private IEnumerator SlideDoor(Vector3 targetPosition)
    {
        _isAnimating = true;

        // Catat posisi awal pintu saat ini
        Vector3 startPosition = _doorTransform.localPosition;
        float time = 0f;

        // Lakukan pengulangan selama waktu animasi kurang dari durasi
        while (time < _duration)
        {
            time = time + Time.deltaTime;

            // Hitung transisi posisi secara mulus (Lerp)
            Vector3 position = Vector3.Lerp(startPosition, targetPosition, time / _duration);

            // Geser pintu sesuai perhitungan
            _doorTransform.localPosition = position;

            // Tunggu frame berikutnya
            yield return null;
        }

        // Pastikan di akhir animasi, posisi pintu tepat di titik target
        _doorTransform.localPosition = targetPosition;
        _isAnimating = false;
    }

    public override void Open()
    {
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }

        // Mulai animasi menggeser ke posisi terbuka
        _animatingDoorCoroutine = StartCoroutine(SlideDoor(_openPosition));

        base.Open();
    }

    public override void Close()
    {
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }

        // Mulai animasi menggeser ke posisi tertutup
        _animatingDoorCoroutine = StartCoroutine(SlideDoor(_closedPosition));

        base.Close();
    }
}