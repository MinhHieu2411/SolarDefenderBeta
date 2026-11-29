
using UnityEngine;

public class HeadingIndicator : MonoBehaviour
{
    [SerializeField] Transform _playerShip;
    [SerializeField] Camera _mainCamera;
    [SerializeField] RectTransform _headingUI;

    [SerializeField] float _indicatorDistance = 200f;

    private void LateUpdate()
    {
        if (_playerShip == null || _mainCamera == null || _headingUI == null)return;
        Vector3 targetPosition = _playerShip.position +_playerShip.forward * _indicatorDistance;

        Vector3 screenPosition = _mainCamera.WorldToScreenPoint(targetPosition);

        if (screenPosition.z <= 0)
        {
            _headingUI.gameObject.SetActive(false);
            return;
        }

        _headingUI.gameObject.SetActive(true);
        _headingUI.position = screenPosition;

        Vector3 worldUp = Vector3.up;

        Vector3 screenUp = Vector3.ProjectOnPlane(
            _mainCamera.WorldToScreenPoint(
                _playerShip.position + worldUp
            ) - _mainCamera.WorldToScreenPoint(_playerShip.position),
            Vector3.forward
        );

        float angle = Mathf.Atan2(
            screenUp.y,
            screenUp.x
        ) * Mathf.Rad2Deg - 90f;

        _headingUI.rotation = Quaternion.Euler(0, 0, angle);
    }
}
