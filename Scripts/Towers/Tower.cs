using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Tower : ATowers, ITower
{
    [SerializeField]
    private int _level = 0; //Start Tower level
    [SerializeField]
    private GameObject _upgradeArmorTowerPrefab; //Array of armory tower for upgrade

    [SerializeField]
    private float _damageResistance = 0.5f; //Get damage from enemy

    [SerializeField]
    private float _enemyDamage = 2.5f; //Set damage to enemy

    [SerializeField]
    private float _fireAngleThreshold = 5f;
    [SerializeField]
    private float _rotationSpeed = 10f;

    [SerializeField]
    private float _fireRate = 5f;
    private float _nextFireTime = 0.5f;

    [SerializeField]
    private GameObject _shellPrefab;

    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private ParticleSystem _muzzleFlash;

    public int Level()
    {
        return _level;
    }

    public override void Update()
    {
        base.Update();

        if (_closestEnemy != null)
        {
            RotateTurretHead();
        }
    }

    public void RotateTurretHead()
    {
        if (_closestEnemy == null || _turretHead == null)
        return;

        Vector3 targetPosition = _closestEnemy.transform.position;
        targetPosition.y = _turretHead.position.y;

        Vector3 direction = targetPosition - _turretHead.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);

        _turretHead.rotation = Quaternion.Slerp(_turretHead.rotation, lookRotation, Time.deltaTime * _rotationSpeed);

        float angleDifference = Quaternion.Angle(_turretHead.rotation, lookRotation);

        if (angleDifference < _fireAngleThreshold && Time.time >= _nextFireTime)
        {
            Shoot();
            _nextFireTime = Time.time + 1f / _fireRate;
            //_nextFireTime = Time.time + _fireRate;
        }
    }

    public void Shoot()
    {
        Vector3 spawnPos = _firePoint.position;
        Quaternion spawnRot = _firePoint.rotation;
        GameObject getShell = Instantiate(_shellPrefab, spawnPos, spawnRot, _firePoint.parent);

        TowerShell shell = getShell.GetComponent<TowerShell>();

        if (shell != null)
        {
            shell.SetTarget(_closestEnemy.transform, _enemyDamage);
        }

        if (_muzzleFlash != null)
        {
            _muzzleFlash.gameObject.SetActive(true);
            _muzzleFlash.Play();
        }

        _audioSource.Play();
    }

    //Call method from UIManager
    public void UpgrateTower()
    {
        if (_upgradeArmorTowerPrefab != null && _isBuilt)
        {
            StartUpgradeTower();
        }
    }

    public void StartUpgradeTower()
    {
        GameObject newTower = Instantiate(_upgradeArmorTowerPrefab, transform.position, transform.rotation, transform.parent);
        newTower.transform.localPosition = Vector3.zero;
        newTower.transform.localRotation = Quaternion.identity;

        Tower newTowerScript = newTower.GetComponent<Tower>();

        BaseTower baseTower = transform.parent.GetComponent<BaseTower>();

        if (baseTower != null)
        {
            baseTower.SetNewTowerScript(newTowerScript);//Send script of new Tower
        }

        Destroy(gameObject);
    }

    public void Damage(float damage)
    {
        _health -= _damageResistance * damage * Time.deltaTime;

        if (_health <= 0 && !_isDestroyed)
        {
            _isDestroyed = true;

            if (_muzzleFlash != null)
            {
                _muzzleFlash.gameObject.SetActive(true);
                _muzzleFlash.Play();
            }

            Instantiate(_towerExplosion, transform.position, Quaternion.identity);

            Destroy(gameObject);
            Destroy(transform.parent.gameObject);
        }
    }

    //Sell Tower
    public void TowerSelled()
    {
        Destroy(gameObject);
        Destroy(transform.parent.gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _radiusRange);
    }
}
