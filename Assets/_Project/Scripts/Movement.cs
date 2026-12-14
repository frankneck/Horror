using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Movement : MonoBehaviour
{
    [Header("Character settings")]
    [SerializeField] private InputActionReference _moveActionReference;
    [SerializeField] private CharacterController _controller;

    [SerializeField, Range(0f, 100f)] private float _maxMoveSpeed = 10f;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        _moveActionReference.action.Enable();
    }

    private void OnDisable()
    {
        _moveActionReference.action.Disable();
    }

    private void Update()
    {
        Vector2 input = _moveActionReference.action.ReadValue<Vector2>();
        Vector3 moveDirection = transform.forward * input.y + transform.right * input.x;

        Vector3 displacement = moveDirection * _maxMoveSpeed * Time.deltaTime;

        _controller.Move(displacement);
    }
}
