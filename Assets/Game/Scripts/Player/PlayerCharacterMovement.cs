using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    [SerializeField] private CharacterController _characterController;

    [Header("Sistem Kecepatan")]
    [SerializeField] private float _walkSpeed = 3f;
    [SerializeField] private float _sprintSpeed = 6f;
    [SerializeField] private float _acceleration = 10f; // Kecepatan pergantian gigi
    private float _currentSpeed;
    private bool _isSprint;
    public bool IsSprint => _isSprint;

    private Vector3 _movementDirection;
    private Vector3 _velocityXZ;

    [Header("Sistem Gravitasi")]
    [SerializeField] private float _gravityScale = 1f;
    private float _velocityY;
    private bool _isGrounded;

    public void SetMoveDirection(Vector2 inputDirection)
    {
        _movementDirection = new Vector3(inputDirection.x, 0, inputDirection.y);
    }

    // MENDENGARKAN STATUS SPRINT
    public void SetSprint(bool isSprint)
    {
        _isSprint = isSprint;
    }

    private void CheckIsGrounded()
    {
        LayerMask groundLayer = LayerMask.GetMask("Ground");
        _isGrounded = Physics.CheckSphere(transform.position, 0.5f, groundLayer);
    }

    private void ResetVelocityY()
    {
        if (_isGrounded == true && _velocityY < 0)
        {
            _velocityY = -2f;
        }
    }

    // MENGHITUNG NAIK-TURUNNYA KECEPATAN (AKSELERASI)
    private void CalculateAcceleration()
    {
        if (_movementDirection.magnitude > 0.01)
        {
            if (_isSprint)
            {
                _currentSpeed = _currentSpeed + _acceleration * Time.deltaTime;
            }
            else
            {
                _currentSpeed = _currentSpeed - _acceleration * Time.deltaTime;
            }

            // Pagar pembatas agar tidak lebih pelan dari jalan, dan tidak lebih cepat dari lari
            _currentSpeed = Mathf.Clamp(_currentSpeed, _walkSpeed, _sprintSpeed);
        }
        else
        {
            _currentSpeed = 0; // Berhenti jika tidak menekan WASD
        }
    }

    private void CalculateVelocityXZ()
    {
        Transform cameraTransform = Camera.main.transform;

        Vector3 xDirection = _movementDirection.x * cameraTransform.right;
        Vector3 zDirection = _movementDirection.z * cameraTransform.forward;
        Vector3 direction = xDirection + zDirection;
        direction.y = 0;

        if (_movementDirection.magnitude > 0.01)
        {
            // Sekarang dikalikan dengan _currentSpeed yang dinamis
            _velocityXZ = direction.normalized * _currentSpeed * Time.deltaTime;
        }
        else
        {
            _velocityXZ = Vector3.zero;
        }
    }

    private void CalculateVelocityY()
    {
        _velocityY = _velocityY + Physics.gravity.y * _gravityScale * Time.deltaTime;
    }

    public void Move()
    {
        CalculateVelocityXZ();
        CalculateVelocityY();

        Vector3 finalVelocity = new Vector3(_velocityXZ.x, _velocityY, _velocityXZ.z);
        _characterController.Move(finalVelocity);
    }

    private void Update()
    {
        CheckIsGrounded();
        CalculateAcceleration(); // Tambahan baru di Update
        ResetVelocityY();
        Move();
    }
}