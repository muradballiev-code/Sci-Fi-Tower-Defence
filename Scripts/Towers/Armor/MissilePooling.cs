using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class MissilePooling : MonoBehaviour
{
    private static MissilePooling _instance;
    public static MissilePooling Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("MissilePooling is NULL");
            }

            return _instance;
        }
    }

    private bool _canSpawn = true;
    [SerializeField] private GameObject _missilePrefab;
    [SerializeField] private int _initialSize = 10;
    [SerializeField]
    private GameObject _missileContainer;


    [SerializeField]
    private List<GameObject> _pool;

    private void Awake()
    {
        _instance = this;
    }

    private void OnEnable()
    {
        _pool = GenerateBullet(_initialSize);
    }

    List<GameObject> GenerateBullet(int missileMaxAmount)
    {
        for (int i = 0; i < missileMaxAmount; i++)
        {
            GameObject missile = Instantiate(_missilePrefab);
            missile.transform.parent = _missileContainer.transform;
            missile.SetActive(false);
            _pool.Add(missile);
        }

        return _pool;
    }

    public GameObject GetBullet()
    {
        if (!_canSpawn)
            return null;

        foreach (var missile in _pool)
        {
            if (missile.activeInHierarchy == false)
            {
                missile.SetActive(true);

                return missile;
            }
        }

        return null;
    }

    public void StopSpawning()
    {
        _canSpawn = false;
    }

    public void ReturnBullet(GameObject missile)
    {
        missile.SetActive(false);
    }
}
