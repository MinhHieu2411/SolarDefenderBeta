using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidField : MonoBehaviour
{
    [Range(100, 1000)] [SerializeField]  int _asteroidNum = 300;
    [Range(100f, 2000f)][SerializeField] float _radius = 300f;
    [Range(1f, 10f)][SerializeField] float _maxScale = 10f;
    [SerializeField] int _spawnPerFrame = 5;
    [SerializeField]  List<GameObject> _asteroidPrefabs;
    Transform _transform;
    Coroutine _spawnRoutine;
    public float Radius => _radius;

     void Awake()
    {
        _transform = transform;
    }

    void OnEnable()
    {
        if (_spawnRoutine == null) _spawnRoutine = StartCoroutine(SpawnAsteroidsRoutine());
    }
    void OnDisable()
    {
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }
    }
    /*
    void SpawnAsteroid()
    {
        for(int i= 0; i < _asteroidNum; ++i)
        {
            GameObject asteroid = Instantiate(_asteroidPrefabs[Random.Range(0, _asteroidPrefabs.Count)], _transform.position, Random.rotation);
            float scale = Random.Range(0.2f, _maxScale);
            asteroid.transform.localScale = new Vector3(scale, scale, scale);
            asteroid.transform.position += Random.insideUnitSphere * _radius;
            //asteroid.transform.rotation = Random.rotation;
            asteroid.GetComponent<Rigidbody>()?.AddTorque(Random.insideUnitCircle * Random.Range(0f, 50f),ForceMode.Impulse);
        }
    }*/
    IEnumerator SpawnAsteroidsRoutine()
    {
        if (_asteroidPrefabs == null || _asteroidPrefabs.Count == 0)
        {
            Debug.LogError("Asteroid Prefabs list is empty!", this);
            _spawnRoutine = null;
            yield break;
        }

        float startTime = Time.realtimeSinceStartup;

        // Cho các hệ thống khác có một frame khởi tạo trước.
        yield return null;

        int spawned = 0;

        while (spawned < _asteroidNum)
        {
            int batchCount = Mathf.Min(
                _spawnPerFrame,
                _asteroidNum - spawned
            );

            for (int i = 0; i < batchCount; i++)
            {
                SpawnSingleAsteroid();
                spawned++;
            }

            // Nhường frame tiếp theo để tránh spike.
            yield return null;
        }

        float elapsed = Time.realtimeSinceStartup - startTime;

        Debug.Log(
            $"Asteroid spawning completed: {spawned} asteroids in {elapsed:F2}s"
        );

        _spawnRoutine = null;
    }

    void SpawnSingleAsteroid()
    {
        GameObject prefab = _asteroidPrefabs[Random.Range(0, _asteroidPrefabs.Count)];
        if (prefab == null) return;

        GameObject asteroid = Instantiate(prefab,_transform.position,Random.rotation);
        float scale = Random.Range(0.2f, _maxScale);
        asteroid.transform.localScale = new Vector3(scale,scale,scale);
        asteroid.transform.position += Random.insideUnitSphere * _radius;
        Rigidbody rb = asteroid.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddTorque(Random.insideUnitCircle * Random.Range(0f, 50f),ForceMode.Impulse);
        }
    }
}
