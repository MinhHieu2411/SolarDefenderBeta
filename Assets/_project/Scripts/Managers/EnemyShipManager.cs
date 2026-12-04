using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class EnemyShipManager : MonoBehaviour
{
    [SerializeField] GameObject[] _enemyShipPrefabs;
    [SerializeField] Transform _playerTransform;
    [SerializeField] int _maxEnemies = 1;
    [SerializeField] float _spawnInterval = 30f, _firstSpawnInterval = 10f;
    [SerializeField] float _minSpawnRange = 500f, _maxSpawnRange = 2000f;

    float _spawnDelay;
    readonly List<GameObject> _enemyShips = new List<GameObject>();


    int ActiveEnemies
    {
        get
        {
            _enemyShips.RemoveAll(e => e == null);
            return _enemyShips.FindAll(e => e.activeInHierarchy).Count;
        }
    }

    void OnEnable()
    {
        _spawnDelay = _firstSpawnInterval;
    }

    void Update()
    {
        if (ActiveEnemies >= _maxEnemies) return;
        if (_playerTransform == null) return;
        _spawnDelay -= Time.deltaTime;
        if (_spawnDelay > 0f) return;

        SpawnEnemyShip();
        _spawnDelay = _spawnInterval;
    }

    void SpawnEnemyShip()
    {
        if (_enemyShipPrefabs == null || _enemyShipPrefabs.Length == 0) return;
        GameObject prefab = _enemyShipPrefabs[Random.Range(0, _enemyShipPrefabs.Length)];
        if (prefab == null) return;

        Vector3 direction = Random.onUnitSphere;
        float distance = Random.Range(_minSpawnRange, _maxSpawnRange);

        Vector3 spawnPosition = _playerTransform.position + direction * distance;
        GameObject enemy = Instantiate(prefab, spawnPosition, Quaternion.identity, transform);
        BotShipController bot = enemy.GetComponent<BotShipController>();

        if (bot == null)
        {
            Destroy(enemy);
            return;
        }
        _enemyShips.Add(enemy);
        bot.ShipDestroyed.AddListener(OnShipDestroyed);
    }

    void OnShipDestroyed(int id)
    {
        for (int i = _enemyShips.Count - 1; i >= 0; i--)
        {
            GameObject ship = _enemyShips[i];

            if (ship == null)
            {
                _enemyShips.RemoveAt(i);
                continue;
            }

            if (ship.GetInstanceID() != id) continue;
            _enemyShips.RemoveAt(i);
            BotShipController bot = ship.GetComponent<BotShipController>();
            if (bot != null)
            {
                bot.ShipDestroyed.RemoveListener(
                    OnShipDestroyed
                );
            }
            Destroy(ship);
            return;
        }
    }
}
