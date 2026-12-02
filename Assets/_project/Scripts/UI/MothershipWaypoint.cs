using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MothershipWaypoint : MonoBehaviour
{

    [Header("Target")]
    [SerializeField] Transform _mothership;
    [SerializeField] Transform _playerShip;
    [SerializeField] Camera _viewCamera;

    [Header("Canvas")]
    [SerializeField] Canvas _canvas;

    [Header("UI Elements")]
    [SerializeField] GameObject _onScreenIcon;
    [SerializeField] RectTransform _offScreenArrow;
    [SerializeField] TMP_Text _distanceLabel;

    [Header("Settings")]
    [SerializeField] float _edgePadding = 55f;
    [SerializeField] float _worldUnitsToMeters = 1f;

    RectTransform _rectTransform;
    RectTransform _canvasRect;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        if(_canvas == null) _canvas.GetComponentInParent<Canvas>();
        if(_canvas != null) _canvasRect = _canvas.GetComponent<RectTransform>();
    }

     void LateUpdate()
    {
        if(_mothership == null || _viewCamera == null || _canvas == null || _canvasRect == null)
        {
            SetVisuals(false);
            return;
        }
        Vector3 viewportPosition = _viewCamera.WorldToViewportPoint(_mothership.position);
        bool isOnScreen =
            viewportPosition.z > 0f &&
            viewportPosition.x >= 0f &&
            viewportPosition.x <= 1f &&
            viewportPosition.y >= 0f &&
            viewportPosition.y <= 1f;
        if (isOnScreen)
        {
            DisplayOnScreen(viewportPosition);
        }
        else
        {
            DisplayOffScreen(viewportPosition);
        }
        UpdateDistance();
    }
    void DisplayOnScreen(Vector3 viewportPosition)
    {
        Vector3 screenPosition = _viewCamera.WorldToScreenPoint(_mothership.position);
        Camera canvasCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
        
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasRect, screenPosition, canvasCamera, out Vector2 localPosition))
        {
            _rectTransform.anchoredPosition = localPosition;
        }
        SetVisuals(true);
    }
    void DisplayOffScreen(Vector3 viewportPosition)
    {
        Vector2 direction = new Vector2((viewportPosition.x - 0.5f) * _canvasRect.rect.width, (viewportPosition.y - 0.5f) * _canvasRect.rect.height);

        if (viewportPosition.z < 0f) direction = -direction;

        if (direction.sqrMagnitude < 0.0001f) direction = Vector2.up;
        direction.Normalize();

        Vector2 halfSize = _canvasRect.rect.size * 0.5f - Vector2.one * _edgePadding;

        halfSize.x = Mathf.Max(0f, halfSize.x);
        halfSize.y = Mathf.Max(0f, halfSize.y);

        float scaleX = Mathf.Abs(direction.x) > 0.0001f ? halfSize.x / Mathf.Abs(direction.x) : float.PositiveInfinity;
        float scaleY = Mathf.Abs(direction.y) > 0.0001f ? halfSize.y / Mathf.Abs(direction.y) : float.PositiveInfinity;
        float scale = Mathf.Min(scaleX, scaleY);
        _rectTransform.anchoredPosition = direction * scale;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        _offScreenArrow.localRotation = Quaternion.Euler(0f, 0f, angle);
        SetVisuals(false);
    }

    void UpdateDistance()
    {
        if (_distanceLabel == null) return;
        Vector3 origin = _playerShip != null ? _playerShip.position : _viewCamera.transform.position;
        float distance = Vector3.Distance(origin, _mothership.position) * _worldUnitsToMeters;

        string distanceText = distance >= 1000f ? $"{distance / 1000f:0.0} km" : $"{distance:0} m";
        _distanceLabel.text = $"MOTHERSHIP  |  {distanceText}";
    }

    void SetVisuals(bool isOnScreen)
    {
        if (_onScreenIcon != null)
            _onScreenIcon.SetActive(isOnScreen);

        if (_offScreenArrow != null)
            _offScreenArrow.gameObject.SetActive(!isOnScreen);
    }

    public void SetViewCamera(Camera camera)
    {
        _viewCamera = camera;
    }
}
