using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPooling : MonoBehaviour
{
    private static BulletPooling _instance;
    public static BulletPooling Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("BulletPooling is NULL");
            }

            return _instance;
        }
    }

    private bool _canSpawn = true;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private int _initialSize = 10;
    [SerializeField]
    private GameObject _bulletContainer;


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

    List<GameObject> GenerateBullet(int bullerMaxAmount)
    {
        for (int i = 0; i < bullerMaxAmount; i++)
        {
            GameObject bullet = Instantiate(_bulletPrefab);
            bullet.transform.parent = _bulletContainer.transform;
            bullet.SetActive(false);
            _pool.Add(bullet);
        }

        return _pool;
    }

    public GameObject GetBullet()
    {
        if (!_canSpawn)
        return null;

        foreach (var bullet in _pool)
        {
            if (bullet.activeInHierarchy == false)
            {
                bullet.SetActive(true);

                return bullet;
            }
        }

        return null;
    }

    public void StopSpawning()
    {
        _canSpawn = false;
    }

    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false);
    }

}
