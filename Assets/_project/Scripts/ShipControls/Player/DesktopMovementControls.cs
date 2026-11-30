using System;
using UnityEngine;

[Serializable]
public class DesktopMovementControls : MovementControlsBase
{
    //limit the cursor zone when transform to movements
    [SerializeField] float _deadZoneRadius = 0.05f;
    Vector2 screenCenter => new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

    bool CanReceiveInput => MissionManager.Instance == null || !MissionManager.Instance.IsGameplayInputBlocked;
    bool _wasPitchInputActive;
    bool _wasYawInputActive;
    public override float yawAmount
    {
        get
        {
            if (!CanReceiveInput) return 0f;

            Vector3 mousePosition = Input.mousePosition;
            float yaw = (mousePosition.x - screenCenter.x) / screenCenter.x;
            return Mathf.Abs(yaw) > _deadZoneRadius ? yaw : 0f;
        }
    }
    public override float pitchAmount
    {
        get
        {
            if (!CanReceiveInput) return 0f;

            Vector3 mousePosition = Input.mousePosition;
            float pitch = (-mousePosition.y + screenCenter.y) / screenCenter.y;
            return Mathf.Abs(pitch) > _deadZoneRadius ? pitch : 0f;
        }
    }
    public override float rollAmount
    {
        get
        {
            if (!CanReceiveInput) return 0f;

            float roll;
            if (Input.GetKey(KeyCode.A))
            {
                roll = 1f;
            }
            else
            {
                roll = Input.GetKey(KeyCode.D) ? -1f : 0f;
            }
            _rollAmount = Mathf.Lerp(_rollAmount, roll, Time.deltaTime * 3f);
            return _rollAmount;
        }
    }
    //basic thruster, heading to use s and w as stepped thruster
    //public override float thrustAmount => Input.GetAxis("Vertical");
    //stepped thruster
    float _thrustAmount = 0f;
    [SerializeField] float _thrustStep = 0.5f;
    private float _rollAmount;

    public override float thrustAmount
    {
        get
        {
            if (!CanReceiveInput) return 0f;

            return _thrustAmount;
        }
    }
    public void Update()
    {
        if (!CanReceiveInput)
        {
            _wasPitchInputActive = false;
            _wasYawInputActive = false;
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            float previousThrust = _thrustAmount;
            _thrustAmount += _thrustStep;
            _thrustAmount = Mathf.Clamp(_thrustAmount, -0.5f, 2f);

            if (_thrustAmount > previousThrust)
            {
                MissionManager.Instance?.ReportProgress("tutorial_forward");
            }
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            float previousThrust = _thrustAmount;
            _thrustAmount -= _thrustStep;
            _thrustAmount = Mathf.Clamp(_thrustAmount, -0.5f, 2f);

            if (_thrustAmount < previousThrust)
            {
                MissionManager.Instance?.ReportProgress("tutorial_backward");
            }
        }
        //pitch
        bool pitchActive = Mathf.Abs(pitchAmount) > 0f;

        if (pitchActive && !_wasPitchInputActive)
        {
            MissionManager.Instance?.ReportProgress("tutorial_pitch");
        }

        _wasPitchInputActive = pitchActive;
        //yaw
        bool yawActive = Mathf.Abs(yawAmount) > 0f;

        if (yawActive && !_wasYawInputActive)
        {
            MissionManager.Instance?.ReportProgress("tutorial_yaw");
        }
        _wasYawInputActive = yawActive;
        //roll
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            MissionManager.Instance?.ReportProgress("tutorial_roll");
        }
    }

}
