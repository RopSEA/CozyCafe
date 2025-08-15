using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCameraController : MonoBehaviour
{
    // In the actual game you'd get player reference from GameManager or by storing it in CameraController directly
    private Transform _player;
    private PlayerInputHandler _playerInputHandler;

    [Tooltip("Default camera position (relative to the player).")]
    public Vector3 defaultPosition = new Vector3(0, 8f, -8f);

    [Tooltip("Default camera angle.")]
    public float defaultAngle = 45;

    [Tooltip("How fast will the camera position pivot to its default position. 0 - no smoothing.")]
    [Range(0f, 5f)]
    public float smoothingStrength = 2f;

    [Tooltip("How much cursor position influences the camera. 0 - no influence.")]
    [Range(0f, 5f)]
    public float cursorInfluenceStrength = 1f;

    private Vector3 _currentPlayerPosition;
    private Vector3 _currentCameraPosition;
    private Vector3 _desiredCameraPosition;

    private Vector3 _cursorPosition;
    private Vector3 _screenCenter;
    private Vector3 _cursorDirection;

    void Start()
    {
        _playerInputHandler = FindObjectOfType<PlayerInputHandler>(); // In the future, have playerInputHandler referenced in GameManager or something
        _player = GameObject.Find("Player").transform;
        _screenCenter = new Vector3(Screen.width / 2, 0, Screen.height / 2);
        transform.rotation = Quaternion.Euler(defaultAngle, 0, 0);
    }

    void Update()
    {
        _currentCameraPosition = transform.position;
        _currentPlayerPosition = _player.position;
        _desiredCameraPosition = _currentPlayerPosition + defaultPosition;

        _cursorPosition = new Vector3(_playerInputHandler.LookInput.x, 0, _playerInputHandler.LookInput.y);
        _cursorDirection = Vector3.ClampMagnitude((_cursorPosition - _screenCenter) / 100, cursorInfluenceStrength);
        // Need to divide (cursorPosition - screenCenter) by some large value (e.g. 100) because otherwise the magnitude is too high for ClampMagnitude to work properly

        _desiredCameraPosition = new Vector3(
            _desiredCameraPosition.x + _cursorDirection.x,
            _desiredCameraPosition.y,
            _desiredCameraPosition.z + _cursorDirection.z
            );

        if (smoothingStrength != 0)
            transform.position = Vector3.Lerp(_currentCameraPosition, _desiredCameraPosition, smoothingStrength * Time.deltaTime);
        else
            transform.position = _desiredCameraPosition;
    }
}
