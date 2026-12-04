using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class MothershipMovementControls : MovementControlsBase
{

    [Header("Movement Settings")]
    [SerializeField] float _cruiseSpeed = 80f;
    [SerializeField] float _brakingAcceleration = 12f;
    [SerializeField] float _speedControlGain = 20f;

    [Header("Arrival Settings")]
    [SerializeField] float _arrivalDistance = 10f;
    [SerializeField] float _arrivalSpeed = 1f;

    Rigidbody _rigidbody;
    Transform _transform;

    Vector3 _destination;
    Vector3 _travelDirection;
    bool _movementEnabled;
    bool _hasDestination;
    bool _hasArrived;
    //test
    bool _showDebug = true;

    float _thrustAmount;
    float _distanceRemaining;
    float _fowardSpeed;
    readonly UnityEvent _destinationReached = new UnityEvent();

    public override float yawAmount => 0f;
    public override float pitchAmount => 0f;
    public override float rollAmount => 0f;
    public override float thrustAmount => _thrustAmount;

    public bool IsMoving => _movementEnabled;
    public bool HasArrived => _hasArrived;
    public float DistanceRemaining => _distanceRemaining;
    public float ForwardSpeed => _fowardSpeed;
    public UnityEvent DestinationReached => _destinationReached;

    private void Awake()
    {
        _rigidbody = GetComponentInParent<Rigidbody>();
        if (_rigidbody == null)
        {
            Debug.LogError(
                "[MothershipMovement] Cannot find Rigidbody",
                this
            );

            enabled = false;
            return;
            if (_showDebug)
            {
                Debug.Log(
                    $"[MothershipMovement] Rigidbody found: {_rigidbody.name}",
                    this
                );
            }
        }
        _transform = _rigidbody.transform;
    }
    private void FixedUpdate()
    {
        UpdateMovement();
    }

     void UpdateMovement()
    {
        if(!_movementEnabled || !_hasDestination || _rigidbody == null)
        {
            _thrustAmount = 0f;
            return;
        }
        Vector3 offset = _destination - _transform.position;
        _distanceRemaining = Vector3.Dot(offset, _travelDirection);
        _fowardSpeed = Vector3.Dot(_rigidbody.velocity, _travelDirection);

        if(_distanceRemaining <= _arrivalDistance)
        {
            Brake();
            return;
        }
        float stoppingSpeed = Mathf.Sqrt(2f * _brakingAcceleration * Mathf.Max(0f, _distanceRemaining - _arrivalDistance));
        float targetSpeed = Mathf.Min(_cruiseSpeed, stoppingSpeed);
        float speedError = targetSpeed - _fowardSpeed;

        _thrustAmount = Mathf.Clamp(speedError / Mathf.Max(_speedControlGain, 0.01f), -1f, 1f);
    }

     void Brake()
    {
        if (Mathf.Abs(_fowardSpeed) > _arrivalSpeed)
        {
            _thrustAmount = Mathf.Clamp(-_fowardSpeed / Mathf.Max(_speedControlGain, 0.01f), -1f, 1f);
            return;
        }

        _thrustAmount = 0f;
        _movementEnabled = false;
        if (_hasArrived) return;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _hasArrived = true;
        _destinationReached.Invoke();
    }
    public void SetDestination(Vector3 destination)
    {
        if (_rigidbody == null) return;

        _destination = destination;
        _travelDirection = _transform.forward.normalized;
        _movementEnabled = false;
        _hasDestination = false;
        _hasArrived = false;
        _thrustAmount = 0f;

        Vector3 offset = destination - _transform.position;
        float forwardDistance = Vector3.Dot(offset, _travelDirection);
        if (forwardDistance <= 0f) return;

        float lateralDistance = Vector3.ProjectOnPlane(offset, _travelDirection).magnitude;
        if (lateralDistance > _arrivalDistance) return;
        _hasDestination = true;
    }
    public void SetMovementEnabled(bool enabled)
    {
        if (enabled && !_hasDestination)
        {
            return;
        }
        _movementEnabled = enabled;

        if (!enabled)
        {
            _thrustAmount = 0f;
        }
    }
}
