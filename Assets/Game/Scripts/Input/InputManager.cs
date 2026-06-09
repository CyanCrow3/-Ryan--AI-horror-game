using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Perhatikan di sini menggunakan GameInputAction.IPlayerActions agar Unity tidak bingung
public class InputManager : MonoBehaviour, GameInputAction.IPlayerActions
{
    private GameInputAction _inputAction;

    [Header("Sinyal ke Kaki Karakter")]
    public UnityEvent<Vector2> OnMoveInput;
    public UnityEvent<bool> OnSprintInput;

    private void Awake()
    {
        // Menyiapkan dan menyalakan Buku Aturan
        _inputAction = new GameInputAction();
        _inputAction.Enable();
        _inputAction.Player.Enable();
        _inputAction.Player.SetCallbacks(this);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // Meneriakkan arah WASD
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        // Nge-print log kalau tombol E (Interact) ditekan
        if (context.performed)
        {
            Debug.Log("Pemain menekan tombol Interact");
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        // Meneriakkan True saat Shift ditahan, dan False saat dilepas
        if (context.performed)
        {
            OnSprintInput?.Invoke(true);
        }
        else if (context.canceled)
        {
            OnSprintInput?.Invoke(false);
        }
    }
}