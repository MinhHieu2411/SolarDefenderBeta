using System.Collections;
using UnityEngine;

public class MothershipController : ShipController
{
    [Header("Mission Startup")]
    [SerializeField] bool _moveOnEnable = false;
    [SerializeField] Transform _initialDestination;

    MothershipMovementControls _mothershipMovement;
    MothershipWeaponControls _mothershipWeapons;

    Transform _currentSupportTarget;

    Coroutine _initializationRoutine;
    public MothershipMovementControls MovementController  => _movementControls as MothershipMovementControls;

    public override void OnEnable()
    {
        base.OnEnable();

        _initializationRoutine = StartCoroutine(InitializeMothership());
    }

    IEnumerator InitializeMothership()
    {
        // Wait until all Awake methods have finished.
        yield return null;

        _mothershipMovement = _movementControls as MothershipMovementControls;

        _mothershipWeapons = _weaponControls as MothershipWeaponControls;

        if (_mothershipMovement == null) yield break;

        if (_mothershipWeapons == null) yield break;
        
        _mothershipMovement.SetMovementEnabled(false);

        _mothershipWeapons.SetPrimaryEnabled(false);
        _mothershipWeapons.SetSupportWeaponsEnabled(false);
        _mothershipWeapons.ClearTargets();

        _currentSupportTarget = null;
        SetMissileLaunchersTarget(null);

        if (_moveOnEnable && _initialDestination != null)
        {
            Debug.Log(
                "[MothershipController] Starting initial movement!"
            );

            BeginMovement(_initialDestination);
        }
        else
        {
            Debug.Log(
                "[MothershipController] Initial movement skipped."
            );
        }
    }

    public override void Update()
    {
        base.Update();
        SyncSupportMissileTarget();
    }

    public override void OnDisable()
    {
        if (_initializationRoutine != null)
        {
            StopCoroutine(_initializationRoutine);
            _initializationRoutine = null;
        }

        StopMovement();
        StopCombat();
        base.OnDisable();
    }
    public void BeginMovement(Vector3 destination)
    {
        if (_mothershipMovement == null) return;

        _mothershipMovement.SetDestination(destination);
        _mothershipMovement.SetMovementEnabled(true);
    }

    public void BeginMovement(Transform destination)
    {
        if (destination == null) return;
        BeginMovement(destination.position);
    }

    public void StopMovement()
    {
        if (_mothershipMovement == null) return;
        _mothershipMovement.SetMovementEnabled(false);
    }
    public void SetBossTarget(Transform target)
    {
        if (_mothershipWeapons == null) return;
        _mothershipWeapons.SetPrimaryTarget(target);
    }

    public void SetBossBlasterEnabled(bool enabled)
    {
        if (_mothershipWeapons == null) return;
        _mothershipWeapons.SetPrimaryEnabled(enabled);
    }

    public void StartBossCombat(Transform boss)
    {
        SetBossTarget(boss);
        SetBossBlasterEnabled(true);
    }

    public void StopBossCombat()
    {
        SetBossBlasterEnabled(false);
        SetBossTarget(null);
    }
    public void SetSupportMissilesEnabled(bool enabled)
    {
        if (_mothershipWeapons == null) return;
        _mothershipWeapons.SetSupportWeaponsEnabled(enabled);

        if (!enabled)
        {
            _currentSupportTarget = null;
            SetMissileLaunchersTarget(null);
        }
    }

    void SyncSupportMissileTarget()
    {
        if (_mothershipWeapons == null) return;

        Transform newTarget = _mothershipWeapons.SupportTarget;
        if (_currentSupportTarget == newTarget) return;

        _currentSupportTarget = newTarget;
        SetMissileLaunchersTarget(_currentSupportTarget);
    }
    void SetMissileLaunchersTarget(Transform target)
    {
        if (_missileLaunchers == null) return;

        foreach (MissileLauncher launcher in _missileLaunchers)
        {
            if (launcher == null) continue;

            launcher.SetTarget(target);
        }
    }
    public void StopCombat()
    {
        StopBossCombat();
        SetSupportMissilesEnabled(false);
    }
    protected override void DestroyShip()
    {
        if (_destroyHandled) return;

        MissionManager.Instance?.FailedMission("Mothership destroyed!");
        base.DestroyShip();
    }
}
