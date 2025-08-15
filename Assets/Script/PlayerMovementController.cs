using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler), typeof(CharacterController))]
public class PlayerMovementController : MonoBehaviour
{
    private CharacterController _characterController;
    private PlayerInputHandler _playerInputHandler;

    [Header("Movement")]
    public float movementSpeed = 6f;
    public float rotationSpeed = 360f;

    [Header("Dash")]
    public bool dashEnabled = true;
    public float dashLength = 0.3f;
    public float dashStrength = 2f;

    [Header("Idle Rotation")]
    public bool idleRotationEnabled = true;
    [Tooltip("How long it takes idling until character model starts rotating towards cursor position.")]
    public float cameraRotationDelay = 2f;

    private Vector3 _movementDirection;

    private Quaternion _forwardDirection;
    private float _lastMovementTime = -1f;
    private Vector3 _cursorPosition;
    private Vector3 _screenCenter;
    private Vector3 _cursorDirection;

    private float _lastDashTime = -1f;
    private bool _isDashing = false;
    private Vector3 _dashDirection;

    private void Start()
    {
        _playerInputHandler = GetComponent<PlayerInputHandler>(); // In the future, have playerInputHandler referenced in GameManager or something
        _characterController = GetComponent<CharacterController>();
        _screenCenter = new Vector3(Screen.width / 2, 0, Screen.height / 2);
    }

    void Update()
    {
        if (_isDashing)
            return;

        _movementDirection = new Vector3(_playerInputHandler.MoveInput.x, 0, _playerInputHandler.MoveInput.y).normalized;

        if (_movementDirection != Vector3.zero)
        {
            _characterController.Move(_movementDirection * movementSpeed * Time.deltaTime);
            _forwardDirection = Quaternion.LookRotation(_movementDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, _forwardDirection, rotationSpeed * Time.deltaTime);
            _lastMovementTime = Time.time;
        }

        if (idleRotationEnabled && _movementDirection == Vector3.zero && Time.time >= _lastMovementTime + cameraRotationDelay)
        {
            _cursorPosition = new Vector3(Input.mousePosition.x, 0, Input.mousePosition.y);
            _cursorDirection = (_cursorPosition - _screenCenter).normalized;
            _forwardDirection = Quaternion.LookRotation(_cursorDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, _forwardDirection, rotationSpeed * Time.deltaTime);
        }

        // There's probably a better way to make a dash but this is the first thing that came to mind.
        if (dashEnabled && Input.GetKeyDown(KeyCode.Space) && Time.time >= _lastDashTime + dashLength)
        {
            _lastDashTime = Time.time;
            StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
    {
        // Can add an animation trigger/VFX here
        _isDashing = true;
        _dashDirection = transform.forward;
        float startTime = Time.time;

        while (Time.time < startTime + dashLength)
        {
            _characterController.Move(_dashDirection * movementSpeed * dashStrength * Time.deltaTime);
            yield return null;
        }

        _isDashing = false;
    }
}
