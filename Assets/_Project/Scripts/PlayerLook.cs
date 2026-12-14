using UnityEngine.InputSystem;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private InputActionReference _lookActionReference;
    [SerializeField, Range(0f, 1f)] private float _sensivity = 0.5f;

    private float _xRotation;

    private Transform _cameraTransform;
    private Vector2 _inputDelta;

    private void Start()
    {
        _cameraTransform = Camera.main.transform;
    }

    private void OnEnable()
    {
        _lookActionReference.action.Enable();
    }

    private void OnDisable()
    {
        _lookActionReference.action.Disable();
    }

    private void Update()
    {
        _inputDelta = _lookActionReference.action.ReadValue<Vector2>() * _sensivity;

        _xRotation -= _inputDelta.y; 
        _xRotation = Mathf.Clamp(_xRotation, -30f, 80f);

        _cameraTransform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * _inputDelta.x);
    }
}