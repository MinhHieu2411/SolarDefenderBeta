using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEditor;
using Random = UnityEngine.Random;

public class BotShipController : ShipController
{
    [SerializeField] float _patrolRange = 2000f, _attackRange = 1000f;
    [SerializeField] LayerMask _targetMask, _playerMask;

    enum EnemyShipState
    {
        None,
        Patrol,
        Attack,
        Reposition,
        Retreat
    };
    BotMovementControls _botMovementControls;
    BotWeaponControl _botWeaponControls;
    EnemyShipState _state = EnemyShipState.None;
    Transform _transform;
    GameObject PlayerShip => GameObject.FindGameObjectWithTag("Player"); 

    [Header("Target Selection")]
    [SerializeField] string _mothershipTag = "Mothership";
    [SerializeField] string _allyShipTag = "AllyShip";

    Transform _attackTarget;
    Transform _target;


    public UnityEvent<int> ShipDestroyed = new UnityEvent<int>();

    //data for debug
    public string ShipState => _state.ToString();
    public string TargetName => _target ? _target.name : "None";
    public string DistanceToTarget
    {
        get
        {
            string distance = string.Empty;
            if (_target)
            {
                distance = $"{Vector3.Distance(_target.position, _transform.position):F2}";
            }
            return distance;
        }
    }
    public string HealthLevel => $"{_damageHandler.Health} / {_damageHandler.MaxHealth}";

    bool HasAttackTarget => _attackTarget != null && _attackTarget.gameObject.activeInHierarchy;
    bool InAttackRange => HasAttackTarget && Vector3.Distance(_attackTarget.position, _transform.position) <= _attackRange;
    bool ShouldRetreat => _damageHandler.Health < (_damageHandler.MaxHealth * 0.3f);
    bool ReachedPatrolTarget => _target != null && Vector3.Distance(_target.position, _transform.position) < 0.15f;
    bool ShouldReposition => Physics.SphereCast(_transform.position, 3f, _transform.forward, out var hit, 100f, _targetMask);
    public float VectorDifference => (PlayerShip.transform.forward - _transform.position).magnitude;

    public override void OnEnable()
    {
        _transform = transform;
        _botMovementControls = (BotMovementControls)_movementControls;
        _botWeaponControls = (BotWeaponControl)_weaponControls;
        _state = EnemyShipState.None;
        _target = null;

        _attackTarget = GetRandomAttackTarget();
        SetState(EnemyShipState.Patrol);
        base.OnEnable();
    }
    public override void OnDisable()
    {
        base.OnDisable();
    }

    public override void Update()
    {
        EnemyShipState state = GetNextState();
        SetState(state);
        base.Update();
    }

     EnemyShipState GetNextState()
    {
        EnemyShipState newState = _state switch
        {
            EnemyShipState.Patrol => Patrol(),
            EnemyShipState.Attack => Attack(),
            EnemyShipState.Reposition => Reposition(),
            EnemyShipState.Retreat => Retreat(),
            _ => EnemyShipState.None
        };
        return newState;
    }

     EnemyShipState Patrol()
    {
        if (ShouldRetreat) return EnemyShipState.Retreat; 
        if (HasAttackTarget) return EnemyShipState.Attack;
        if (ReachedPatrolTarget)
        {
            _target.position = Random.insideUnitSphere * _patrolRange;
        }
        return EnemyShipState.Patrol;
    }
    EnemyShipState Attack()
    {
        if (ShouldRetreat) return EnemyShipState.Retreat;
        if (!HasAttackTarget) return EnemyShipState.Patrol;
        return ShouldReposition ? EnemyShipState.Reposition : EnemyShipState.Attack;
    }
    EnemyShipState Reposition()
    {
        if (ShouldRetreat) return EnemyShipState.Retreat;
        if (!HasAttackTarget) return EnemyShipState.Patrol;
        return Vector3.Distance(_target.position, _transform.position) < 100f ? EnemyShipState.Attack : EnemyShipState.Reposition;
    }
    EnemyShipState Retreat()
    {
        return EnemyShipState.Retreat;
    }

    void SetState(EnemyShipState state)
    {
        if (_state == state) return;
        if (_target != null && _target != _attackTarget)
        {
            Destroy(_target.gameObject);
        }
        _state  = state;
        switch (state)
        {
            case EnemyShipState.Patrol:
                if (!_target)
                {
                    _target = new GameObject("Patrol Target").transform;
                    _target.position = Random.insideUnitSphere * _patrolRange;
                    _botMovementControls.SetTarget(_target);
                }
                break;
            case EnemyShipState.Attack:
                if (!HasAttackTarget) break;

                _target = _attackTarget;
                _botMovementControls.SetTarget(_target);
                SetWeaponTarget(_target, _attackRange, _targetMask);
                break;
            case EnemyShipState.Reposition:
                _botMovementControls.SetTarget(_target = GetRepositionTarget());
                SetWeaponTarget(null, 0, 0);
                break;
            case EnemyShipState.Retreat:
                _botMovementControls.SetTarget(_target = GetRetreatTarget());
                SetWeaponTarget(null, 0, 0);
                break;
        }
    }
    Transform GetRandomAttackTarget()
    {
        /*List<Transform> targets = new List<Transform>();
        ShipController[] ships = FindObjectsOfType<ShipController>();
        foreach (ShipController ship in ships)
        {
            if (ship == this) continue;
            if (!ship.gameObject.activeInHierarchy) continue;
            string shipTag = ship.gameObject.tag;

            if (shipTag == "Player" || shipTag == _mothershipTag || shipTag == _allyShipTag)
            {
                targets.Add(ship.transform);
            }
        }

        if (targets.Count == 0)
        {
            return null;
        }

        Transform selected = targets[Random.Range(0, targets.Count)];
        Debug.Log($"[BOT TARGET] {name} selected: {selected.name} | Tag: {selected.tag}", this);
        return selected;*/
            List<Transform> targets = new List<Transform>();

            ShipController[] ships = FindObjectsOfType<ShipController>();

            foreach (ShipController ship in ships)
            {
                if (ship == this) continue;
                if (!ship.gameObject.activeInHierarchy) continue;

                Debug.Log(
                    $"[BOT TARGET CHECK] {ship.name} | " +
                    $"Tag: {ship.gameObject.tag} | " +
                    $"Type: {ship.GetType().Name}"
                );

                string shipTag = ship.gameObject.tag;

                if (shipTag == "Player" ||
                    shipTag == _mothershipTag ||
                    shipTag == _allyShipTag)
                {
                    targets.Add(ship.transform);
                }
            }

            if (targets.Count == 0)
            {
                Debug.LogWarning("[BOT TARGET] No valid targets found!");
                return null;
            }

            Transform selected = targets[Random.Range(0, targets.Count)];

            Debug.Log(
                $"[BOT TARGET SELECTED] {name} -> {selected.name} ({selected.tag})"
            );

            return selected;
        
    }
    Transform GetRepositionTarget()
    {
        var target = new GameObject("Reposition Target").transform;
        var rand = Random.Range(1, 4);
        var right = _transform.right;
        var up = _transform.up;
        var direction = rand switch
        {
            1 => right,
            2 => right * -1,
            3 => up,
            4 => up * -1,
            _ => _transform.forward * -1
        };
        target.position = _transform.position + direction * 250f;
        return target;
    }
    private Transform GetRetreatTarget()
    {

        Vector3 threatPosition = HasAttackTarget ? _attackTarget.position : _transform.position + _transform.forward;
        Vector3 direction = (_transform.position - threatPosition).normalized;
        Transform target = new GameObject("Retreat Target").transform;
        target.position = _transform.position + direction * 5000f;
        return target;
    }

    void SetWeaponTarget(Transform target, float attackRange, int targetMask)
    {
        foreach(MissileLauncher launcher in _missileLaunchers)
        {
            launcher.SetTarget(target);
        }
        _botWeaponControls.SetTarget(target, attackRange, targetMask);
    }
    protected override void DestroyShip()
    {
        if (_destroyHandled) return;

        ShipDestroyed.Invoke(gameObject.GetInstanceID());

        base.DestroyShip();
    }
}
