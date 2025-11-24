#nullable enable

using UnityEngine;
using UnityEngine.InputSystem;

namespace Infrastructure
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Camera? _mainCamera;
        [SerializeField] private float _moveSpeed = 10f;
        [SerializeField] private float _zoomSpeed = 5f;
        [SerializeField] private float _minZoom = 5f;
        [SerializeField] private float _maxZoom = 50f;
        [SerializeField] private float _dragSpeed = 2f;

        private InputAction? _moveAction;
        private bool _isDragging;
        private Vector3 _dragOrigin;

        private void Awake()
        {
            if (_mainCamera == null)
                _mainCamera = Camera.main;

            var inputActions = new InputSystem_Actions();
            _moveAction = inputActions.Player.Move;
            _moveAction.Enable();
        }

        private void OnDestroy()
        {
            _moveAction?.Disable();
        }

        private void Update()
        {
            HandleMovement();
            HandleZoom();
            HandleDrag();
        }

        private void HandleMovement()
        {
            var moveInput = _moveAction?.ReadValue<Vector2>() ?? Vector2.zero;
            if (moveInput.sqrMagnitude > 0.01f)
            {
                var moveDirection = new Vector3(moveInput.x, 0, moveInput.y);
                transform.position += moveDirection * (_moveSpeed * Time.deltaTime);
            }
        }

        private void HandleZoom()
        {
            var mouse = Mouse.current;
            if (mouse != null)
            {
                var scrollDelta = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scrollDelta) > 0.01f && _mainCamera != null)
                {
                    var currentPosition = _mainCamera.transform.localPosition;
                    var newY = Mathf.Clamp(currentPosition.y - scrollDelta * _zoomSpeed * 0.01f, _minZoom, _maxZoom);
                    _mainCamera.transform.localPosition = new Vector3(currentPosition.x, newY, currentPosition.z);
                }
            }
        }

        private void HandleDrag()
        {
            var mouse = Mouse.current;
            if (mouse == null || _mainCamera == null)
                return;

            if (mouse.rightButton.wasPressedThisFrame)
            {
                _isDragging = true;
                var mousePosition = mouse.position.ReadValue();
                _dragOrigin = _mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, _mainCamera.transform.position.y));
            }

            if (mouse.rightButton.wasReleasedThisFrame)
            {
                _isDragging = false;
            }

            if (_isDragging)
            {
                var currentMousePosition = mouse.position.ReadValue();
                var worldPosition = _mainCamera.ScreenToWorldPoint(new Vector3(currentMousePosition.x, currentMousePosition.y, _mainCamera.transform.position.y));
                var delta = _dragOrigin - worldPosition;
                transform.position += new Vector3(delta.x, 0, delta.z) * _dragSpeed;

                _dragOrigin = _mainCamera.ScreenToWorldPoint(new Vector3(currentMousePosition.x, currentMousePosition.y, _mainCamera.transform.position.y));
            }
        }
    }
}
