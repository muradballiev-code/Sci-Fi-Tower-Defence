using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletPooling : MonoBehaviour
{
    private static EnemyBulletPooling _instance;
    public static EnemyBulletPooling Instance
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
    [SerializeField]
    private GameObject _bulletPrefab;
    [SerializeField]
    private int _initialSize;
    [SerializeField]
    private GameObject _bulletContainer;

    [SerializeField]
    private List<GameObject> _pool;

    private void Awake()
    {
        _instance = this;
    }
}
