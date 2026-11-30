using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEngine;

public class ShipController : MonoBehaviour
{
    [SerializeField] Shield _shield;
    [Header("Ship input controls")] [SerializeField] protected MovementControlsBase _movementControls;
    [SerializeField] protected WeaponControlsBase _weaponControls;
    [Header("Player")] [SerializeField] ShipDataSo _shipData;

    [Header("Ship components")]
    [SerializeField] List<ShipEngine> _engines;

    [Header("Ship components")]
    [SerializeField] List<Blaster> _blasters;
    [SerializeField] protected List<MissileLauncher> _missileLaunchers;

    [Header("Ship components")][SerializeField] AnimateCockpitControls _cockpitControls;


    [Header("Simulation values")]

    [Range(-1f, 1f)]
    [SerializeField] float _pitchAmount = 0f;

    [Range(-1f, 1f)]
    [SerializeField] float _rollAmount = 0f;

    [Range(-1f, 1f)]
    [SerializeField] float _yawAmount = 0f;

    Rigidbody _rigidbody;
    bool _destroyHandled;
    protected DamageHandler _damageHandler;
    iMovementControls MovementInput => _movementControls;
    iWeaponControls WeaponInput => _weaponControls;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        _damageHandler = GetComponent<DamageHandler>();
    }

    void Start()
    {
        foreach (ShipEngine engine  in _engines)
        {
            engine.Init(MovementInput, _rigidbody, _shipData.ThrustForce/_engines.Count);
        }
        foreach(Blaster blaster in _blasters)
        {
            blaster.Init(WeaponInput, _shipData.BlasterCoolDown,_shipData.BlasterLaunchForce, _shipData.BlasterProjectileDuration, _shipData.BlasterDamage, _rigidbody);
        }
        foreach (MissileLauncher missileLauncher in _missileLaunchers)
        {
            missileLauncher.Init(WeaponInput);
        }
        if (_cockpitControls != null)
        {
            _cockpitControls.Init(MovementInput);
        }
        if (_shield)
        {
            _shield.Init(_shipData.ShieldStrength);
        }
        
    }
    public virtual void OnEnable()
    {
        if (_damageHandler == null) return;

        _destroyHandled = false;
        _damageHandler.Init(_shipData.MaxHealth);
        _damageHandler.HealthChanged.AddListener(OnHealthChanged);
        _damageHandler.ObjectDestroyEvent.AddListener(DestroyShip);
    }
    public virtual void OnDisable()
    {
        if (_damageHandler == null) return;

        _damageHandler.HealthChanged.RemoveListener(OnHealthChanged);
        _damageHandler.ObjectDestroyEvent.RemoveListener(DestroyShip);
    }
    public virtual void Update()
    {
        _pitchAmount = MovementInput.pitchAmount;
        _rollAmount = MovementInput.rollAmount;
        _yawAmount = MovementInput.yawAmount;
    }

    //ship movements and env around
    void FixedUpdate()
    {
        //player movement
        if(!Mathf.Approximately(0f, _pitchAmount))
        {
            _rigidbody.AddTorque(transform.right * (_shipData.PitchForce*_pitchAmount*Time.fixedDeltaTime));
        }
        if (!Mathf.Approximately(0f, _rollAmount))
        {
            _rigidbody.AddTorque(transform.forward * (_shipData.RollForce * _rollAmount *Time.fixedDeltaTime));
        }
        if (!Mathf.Approximately(0f, _yawAmount))
        {
            _rigidbody.AddTorque(transform.up *(_yawAmount *_shipData.YawForce * Time.fixedDeltaTime));
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
    }
    private void OnHealthChanged()
    {
    }
    private void DestroyShip()
    {
        if (_destroyHandled) return;
        _destroyHandled = true;
        if (CompareTag("Player"))
        {
            PlayerDeadUI.Instance?.ShowDeadPanel();
        }
        if (CompareTag("Enemy"))
        {
            MissionManager.Instance?.ReportProgress("tutorial_destroy");
        }
        gameObject.SetActive(false);
    }
    public void Resupply()
    {
        if (_damageHandler != null)
        {
            _damageHandler.Init(_shipData.MaxHealth);
        }

        if (_shield != null)
        {
            _shield.Init(_shipData.ShieldStrength);
        }
        foreach (MissileLauncher launcher in _missileLaunchers)
        {
            if (launcher != null)
            {
                launcher.Resupply();
            }
        }
        foreach (Blaster blaster in _blasters)
        {
            blaster.Resupply();
        }

        MissionManager.Instance?.ReportProgress("tutorial_supply");
    }
}
