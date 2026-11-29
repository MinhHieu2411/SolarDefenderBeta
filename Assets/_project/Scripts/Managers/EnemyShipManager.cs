using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class EnemyShipManager : MonoBehaviour
{
    [SerializeField] GameObject[] _enemyShipPrefabs;
    [SerializeField] int _maxEnemies = 1;
    [SerializeField] float _spawnInterval = 30f, _firstSpawnInterval = 10f;
    [SerializeField] float _minSpawnRange = 500f, _maxSpawnRange = 2000f;

    List<GameObject> _enemyShips;
    float _spawnDelay;
    Transform _transform;
    int MaxEnemies { get; set; }
    float SpawnInterval {  get; set; }
    int ActiveEnemies => _enemyShips.Count(e  => e.activeSelf);
    bool CanSpawnEnemyShip
    {
        get
        {
            _spawnDelay -= Time.deltaTime;
            return _spawnDelay <= 0f && ActiveEnemies < MaxEnemies;
        }
    }

    GameObject RandomPrefab => _enemyShipPrefabs[Random.Range(0, _enemyShipPrefabs.Length)];

     void Awake()
    {
        _transform = transform;
        MaxEnemies = _maxEnemies;
        SpawnInterval = _spawnInterval;
    }
     void OnEnable()
    {
        _enemyShips = new List<GameObject>();
        _spawnDelay = _firstSpawnInterval;
    }
     void Update()
    {
        if (CanSpawnEnemyShip)
        {
            SpawnEnemyShip();
        }
    }

     void SpawnEnemyShip()
    {
        var spawnPosition = Random.insideUnitSphere * Random.Range(_minSpawnRange, _maxSpawnRange);
        var enemy = Instantiate(RandomPrefab, _transform);
        enemy.GetComponent<BotShipController>().ShipDestroyed.AddListener(OnShipDestroyed);
        enemy.transform.position = spawnPosition;
        _spawnDelay = SpawnInterval;
    }

     void OnShipDestroyed(int id)
    {
        for (var i = 0; i <  _enemyShips.Count; ++i)
        {
            var ship  = _enemyShips[i];
            if (ship.GetInstanceID() != id) continue;
            _enemyShips.RemoveAt(i);
            ship.GetComponent<BotShipController>().ShipDestroyed.RemoveListener(OnShipDestroyed);
            Destroy(gameObject);
            return;
        }
        ++MaxEnemies;
    }
}
