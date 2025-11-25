#nullable enable

using UnityEngine;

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

        private bool _isDragging;
        private Vector3 _dragOrigin;

        private void Awake()
        {
            if (_mainCamera == null)
                _mainCamera = Camera.main;
        }

        private void Update()
        {
            HandleMovement();
            HandleZoom();
            HandleDrag();
        }

        private void HandleMovement()
        {
            var horizontal = Input.GetAxis("Horizontal");
            var vertical = Input.GetAxis("Vertical");
            
            if (Mathf.Abs(horizontal) > 0.01f || Mathf.Abs(vertical) > 0.01f)
            {
                var moveDirection = new Vector3(horizontal, 0, vertical);
                transform.position += moveDirection * (_moveSpeed * Time.deltaTime);
            }
        }

        private void HandleZoom()
        {
            var scrollDelta = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scrollDelta) > 0.01f && _mainCamera != null)
            {
                var currentPosition = _mainCamera.transform.localPosition;
                var newY = Mathf.Clamp(currentPosition.y - scrollDelta * _zoomSpeed, _minZoom, _maxZoom);
                _mainCamera.transform.localPosition = new Vector3(currentPosition.x, newY, currentPosition.z);
            }
        }

        private void HandleDrag()
        {
            if (_mainCamera == null)
                return;

            if (Input.GetMouseButtonDown(1))
            {
                _isDragging = true;
                var mousePosition = Input.mousePosition;
                _dragOrigin = _mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, _mainCamera.transform.position.y));
            }

            if (Input.GetMouseButtonUp(1))
            {
                _isDragging = false;
            }

            if (_isDragging)
            {
                var currentMousePosition = Input.mousePosition;
                var worldPosition = _mainCamera.ScreenToWorldPoint(new Vector3(currentMousePosition.x, currentMousePosition.y, _mainCamera.transform.position.y));
                var delta = _dragOrigin - worldPosition;
                transform.position += new Vector3(delta.x, 0, delta.z) * _dragSpeed;

                _dragOrigin = _mainCamera.ScreenToWorldPoint(new Vector3(currentMousePosition.x, currentMousePosition.y, _mainCamera.transform.position.y));
            }
        }
    }
}
