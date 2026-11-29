using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] Transform _base, _gun, _target;
    [SerializeField] float _rotateSpeed = 100f;
    Vector3 TargetPosition => _target ? _target.position : Vector3.zero;
    Quaternion _baseTargetDirection;
    Vector3 _gunTargetElevation;
    private void Update()
    {
        if(!_target) return;
        HorizontalRotation();
        VerticalRotation();

    }
    private void LateUpdate()
    {
        if(!_target) return;
        var from = Quaternion.LookRotation(_base.forward, _base.up);
        _base.rotation = Quaternion.RotateTowards(from, _baseTargetDirection, _rotateSpeed * Time.deltaTime);
    }

    private void HorizontalRotation()
    {
        //rotate base on y
        var up = _base.up;
        var directionToTarget = Vector3.ProjectOnPlane(TargetPosition - _base.position, up);
        _baseTargetDirection = Quaternion.LookRotation(directionToTarget, up);
    }

    private void VerticalRotation()
    {
        var targetPosition = _gun.InverseTransformDirection(_target.position - _gun.position);
        var projectedAngle = Vector3.ProjectOnPlane(targetPosition, Vector3.up);
        var elevation = Vector3.Angle(projectedAngle, targetPosition) * Mathf.Sign(targetPosition.y);
        if(Mathf.Abs(elevation) > Mathf.Epsilon)
        {
            _gunTargetElevation = Vector3.right * -elevation;
        }
        else
        {
            _gunTargetElevation = Vector3.zero;
        }
    }
}
