
using UnityEngine;

public class MothershipWeaponControls : WeaponControlsBase
{
    [Header("Primary Heavy Blaster")]
    [SerializeField] Transform _primaryAimOrigin;
    [SerializeField] float _primaryAttackRange = 5000f;
    [SerializeField] float _primaryMaxAngle = 12f;
    [SerializeField] LayerMask _primaryTargetMask;

    [Header("Secondary Support Missiles")]
    [SerializeField] float _supportSearchRange = 2500f;
    [SerializeField] LayerMask _supportTargetMask;
    [SerializeField] float _targetRefreshInterval = 0.5f;

    [Header("Target Detection")]
    [SerializeField] int _maxDetectedColliders = 64;

    Transform _primaryTarget;
    Transform _supportTarget;

    bool _primaryEnabled;
    bool _supportEnabled;

    Collider[] _detectedColliders;
    float _nextTargetRefreshTime;

    Transform AimOrigin => _primaryAimOrigin != null ? _primaryAimOrigin : transform;
    public override bool PrimaryWeapon => _primaryEnabled && CanFirePrimary();
    public override bool SecondaryWeapon => _supportEnabled && IsSupportTargetValid();

    public Transform SupportTarget => IsSupportTargetValid() ? _supportTarget : null;
    public Transform PrimaryTarget => _primaryTarget;

    public bool PrimaryEnabled => _primaryEnabled;
    public bool SupportEnabled => _supportEnabled;

    void Awake()
    {
        _detectedColliders = new Collider[Mathf.Max(1, _maxDetectedColliders)];
    }

    void Update()
    {
        if (!_supportEnabled)
        {
            _supportTarget = null;
            return;
        }
        if (Time.time < _nextTargetRefreshTime && IsSupportTargetValid())
        {
            return;
        }
        _nextTargetRefreshTime = Time.time + Mathf.Max(0.05f, _targetRefreshInterval);
        FindSupportTarget();
    }
    public void SetPrimaryTarget(Transform target)
    {
        _primaryTarget = target;
    }

    public void SetPrimaryEnabled(bool enabled)
    {
        _primaryEnabled = enabled;
    }

    bool CanFirePrimary()
    {
        if (_primaryTarget == null || !_primaryTarget.gameObject.activeInHierarchy)
        {
            return false;
        } 

        Vector3 direction = _primaryTarget.position - AimOrigin.position; 
        float distance = direction.magnitude;

        if (distance <= 0.01f || distance > _primaryAttackRange)
        {
            return false;
        } 
        direction.Normalize(); 
        float angle = Vector3.Angle(AimOrigin.forward, direction);

        if (angle > _primaryMaxAngle)
        {
            return false;
        }

        if (!Physics.Raycast(AimOrigin.position, AimOrigin.forward, out RaycastHit hit, _primaryAttackRange, _primaryTargetMask, QueryTriggerInteraction.Ignore))
        {
            return false;
        }
        return IsSameTarget(hit.transform, _primaryTarget);
    }
    public void SetSupportWeaponsEnabled(bool enabled)
    {
        _supportEnabled = enabled;
        if (!enabled)
        {
            _supportTarget = null;
        }
        else
        {
            _nextTargetRefreshTime = 0f;
        }
    }

    void FindSupportTarget()
    {
        _supportTarget = null;

        int count = Physics.OverlapSphereNonAlloc(transform.position, _supportSearchRange, _detectedColliders, _supportTargetMask, QueryTriggerInteraction.Ignore);
        float closestDistance = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider detected = _detectedColliders[i];
            if (detected == null) continue;
            BotShipController bot = detected.GetComponentInParent<BotShipController>();

            if (bot == null) continue;
            Transform candidate = bot.transform;
            if (!candidate.gameObject.activeInHierarchy) continue;
            if (!candidate.CompareTag("Enemy")) continue;
            if (IsSameTarget(candidate, _primaryTarget)) continue;

            float distance = Vector3.Distance(transform.position, candidate.position);

            if (distance >= closestDistance) continue;
            closestDistance = distance;
            _supportTarget = candidate;
        }
    }

    bool IsSupportTargetValid()
    {
        if (_supportTarget == null) return false;

        if (!_supportTarget.gameObject.activeInHierarchy)
            return false;

        return Vector3.Distance(transform.position, _supportTarget.position) <= _supportSearchRange;
    }
    bool IsSameTarget(Transform a, Transform b)
    {
        if (a == null || b == null) return false;
        return a == b ||a.IsChildOf(b) || b.IsChildOf(a);
    }

    public void ClearTargets()
    {
        _primaryTarget = null;
        _supportTarget = null;
    }
}
