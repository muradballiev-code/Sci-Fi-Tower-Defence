using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    private static SpawnManager _instance;
    public static SpawnManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("SpawnManager is NULL");
            }

            return _instance;
        }
    }
    private void Awake()
    {
        _instance = this;
    }

    private bool _canSpawn = true;

    private int _currentPrefab;

    [SerializeField]
    private Transform _enemySpawnPoint;
    [SerializeField]
    private GameObject _enemyParentContainer;

    [SerializeField]
    private GameObject[] _enemysPrefab;
    [SerializeField]
    private List<GameObject> _enemyList;

    //Get level from UIManager Script
    public void GetLevel(int level)
    {
        if (level <= _enemysPrefab.Length)
        {
            _currentPrefab = level - 1;
        }
        else
        {
            _currentPrefab = Random.Range(0, _enemysPrefab.Length);
        }
    }

    //Call method from UIManager script
    public void StartGenerateEnemyList(int count)
    {
        _enemyList = GenereateEnemy(count);
    }

    List<GameObject> GenereateEnemy(int enemyMaxAmount)
    {
        for (int i = 0; i < enemyMaxAmount; i++)
        {
            GameObject enemy = Instantiate(_enemysPrefab[_currentPrefab]);
            enemy.transform.parent = _enemyParentContainer.transform;
            enemy.SetActive(false);
            _enemyList.Add(enemy);
        }

        return _enemyList;
    }

    //Call method from UIManager script
    public GameObject StartEnemySpawn()
    {
        if (!_canSpawn)
            return null;

        foreach (var enemy in _enemyList)
        {
            if (enemy.activeInHierarchy == false)
            {
                enemy.transform.position = _enemySpawnPoint.position;
                enemy.transform.rotation = _enemySpawnPoint.rotation;

                enemy.SetActive(true);

                return enemy;
            }
        }

        Debug.LogWarning("SpawnManager, Enemy pool exhausted! Current size: " + _enemyList.Count);
        return null;
    }

    public void StopSpawning()
    {
        _canSpawn = false;
    }

    //When Enemy destroyed or escaped then delete it from Hierarchy and List
    public void DestroyEnemyByOne(GameObject enemyDestroy)
    {
        if (enemyDestroy == null) return;

        if (_enemyList.Contains(enemyDestroy))
        {
            enemyDestroy.SetActive(false);
            Destroy(enemyDestroy);
            _enemyList.Remove(enemyDestroy);

            Debug.Log($"Enemy destroyed! Pool size now: {_enemyList.Count}");
        }
        else
        {
            Debug.Log("Enemy not found in pool!");
        }
    }

    //Delete all enemy in herarchy and List from UIManager before new level
    public void ClearAllEnemies()
    {
        foreach (var enemy in _enemyList)
        {
            if (enemy != null)
                Destroy(enemy);
        }
        _enemyList.Clear();
    }
}
