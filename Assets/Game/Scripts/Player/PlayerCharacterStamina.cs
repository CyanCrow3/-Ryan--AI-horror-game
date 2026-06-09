using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    [Header("Pengaturan Stamina")]
    [SerializeField] private float _maxStamina = 100f;
    [SerializeField] private float _sprintStaminaCost = 20f;
    [SerializeField] private float _staminaRegenValue = 20f;

    private float _currentStamina;

    [Header("Referensi Modul")]
    [SerializeField] private PlayerCharacterMovement _characterMovement;

    private void Awake()
    {
        // Isi penuh tangki stamina saat game baru dimulai
        _currentStamina = _maxStamina;
    }

    public void CalculateStamina()
    {
        // Mengintip script movement: "Apakah pemain sedang lari?"
        if (_characterMovement.IsSprint)
        {
            // Jika tangki masih ada isinya
            if (_currentStamina > 0)
            {
                // Kuras staminanya secara perlahan
                _currentStamina = _currentStamina - _sprintStaminaCost * Time.deltaTime;
            }
            else
            {
                // Jika tangki habis, paksa karakter berhenti lari!
                _characterMovement.SetSprint(false);
            }
        }
        else
        {
            // Jika tidak sedang lari, isi kembali tangki staminanya
            _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime;
        }

        // Pagar pembatas agar stamina tidak minus atau meluber dari batas maksimal
        _currentStamina = Mathf.Clamp(_currentStamina, 0, _maxStamina);
    }

    private void Update()
    {
        // Jalankan mesin perhitungannya terus-menerus
        CalculateStamina();
    }
}