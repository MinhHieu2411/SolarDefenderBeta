using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(AudioSource))]
public class MissileLauncher : MonoBehaviour
{
    [SerializeField] GameObject _misslePrefab;
    [SerializeField] int _missiles = 4, _reload = 4;
    [SerializeField] float _coolDown = 2f, _reloadTime = 10f;
    [SerializeField] AudioClip _launchSound, _emptySound;


    public int MissileCapacity => _missiles;
    public int Missiles => _missileRemaining;
    public float ReloadPercent => 1f - (_reloadDelay/_reloadTime);
    public int Reloads => _reloadRemaining;
    public bool Reloading => _missileRemaining < 1 && _reloadRemaining > 0 && _reloadDelay > 0f;
    public UnityEvent MissileFired, MissileReloaded;
    AudioSource _audioSource;
    iWeaponControls _weaponInput;

    Transform _transform, _target;
    RadarScreen _radarScreen;
    int _missileRemaining, _reloadRemaining;
    float _fireDelay, _reloadDelay;
    bool CanFire
    {
        get
        {
            if (_missileRemaining < 1) return false;
            _fireDelay -= Time.deltaTime;
            return _fireDelay <= 0f;
        }
    }
    bool CanReload
    {
        get
        {
            if (_missileRemaining > 0 ||  _reloadRemaining < 1) return false;
            _reloadDelay -= Time.deltaTime;
            return _reloadDelay <= 0f;
        }
    }
     void Awake()
    {
        MissileFired = new UnityEvent();
        MissileReloaded = new UnityEvent();
        _transform = transform;
        _radarScreen = FindObjectOfType<RadarScreen>();
        _audioSource = SoundManager.Configure3DAudioSource(GetComponent<AudioSource>());
    }
     void OnEnable()
    {
        _missileRemaining = _missiles;
        _reloadRemaining = _reload;
        _fireDelay = 0f;
        _reloadDelay = _reloadTime;
    }
     void Update()
    {
        if (CanReload)
        {
            ReloadMissile();
        }
        if(CanFire && _weaponInput is { SecondaryWeapon: true})
        {
            FireMissile();
        }
    }

     void FireMissile()
    {
        if (_launchSound && _missileRemaining > 0)
        {
            _audioSource.PlayOneShot(_launchSound, 2f);
        }
        var missile = Instantiate(_misslePrefab, _transform.position, _transform.rotation).GetComponent<Missile>();
        MissionManager.Instance?.ReportProgress("tutorial_weapon2");
        if (_radarScreen)
        {
            missile.Init(_target ? _target : _radarScreen.LockOnTarget);
        }
        missile.gameObject.SetActive(true);
        _missileRemaining--;
        _fireDelay = _coolDown;

        MissileFired.Invoke();
    }

     void ReloadMissile()
    {
        _reloadRemaining--;
        _missileRemaining = _missiles;
        _reloadDelay = _reloadTime;
        _fireDelay = 0f;

        MissileReloaded.Invoke();
    }

    internal void Init(iWeaponControls weaponInput)
    {
        _weaponInput = weaponInput;
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }
    public void Resupply()
    {
        _reloadRemaining = _reload;
        _missileRemaining = _missiles;

        _fireDelay = 0f;
        _reloadDelay = _reloadTime;

        MissileReloaded.Invoke();
    }
}
