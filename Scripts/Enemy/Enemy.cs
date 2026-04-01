using UnityEngine;
using UnityEngine.AI;

public class Enemy : AEnemy, IEnemy
{
    private float _fireAngleThreshold = 5f;
    [SerializeField]
    private float _fireRate = 5f;
    private float _nextFireTime = 0.5f;

    [SerializeField]
    private GameObject _bulletPrefab;

    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private ParticleSystem _muzzleFlash;

    protected override void Update()
    {
        base.Update();

        if (_closestTower != null)
        {
            RotationHead();
        }
    }

    public void RotationHead()
    {
        if (_closestTower == null || _enemyHead == null)
            return;

        Vector3 targetPosition = _closestTower.transform.position;
        targetPosition.y = _enemyHead.position.y;

        Vector3 direction = targetPosition - _enemyHead.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);

        _enemyHead.rotation = Quaternion.Slerp(_enemyHead.rotation, lookRotation, Time.deltaTime * 10);

        float angleDifference = Quaternion.Angle(_enemyHead.rotation, lookRotation);

        if (angleDifference < _fireAngleThreshold && Time.time >= _nextFireTime)
        {
            Shoot();
            _nextFireTime = Time.time + 1f / _fireRate;
        }
    }

    public void Shoot()
    {
        Vector3 spawnPos = _firePoint.position;
        Quaternion spawnRot = _firePoint.rotation;

        GameObject bullet = Instantiate(_bulletPrefab, _firePoint.position, _firePoint.rotation, _firePoint.parent);

        if (bullet != null)
        {
            EnemyBullet bulletScript = bullet.GetComponent<EnemyBullet>();

            if (bulletScript != null && _closestTower != null)
            {
                bulletScript.SetTarget(_closestTower.transform, _damageTower);
            }

            if (_audioSource != null)
            {
                _audioSource.Play();
            }
            

            if (_muzzleFlash != null)
            {
                _muzzleFlash.gameObject.SetActive(true);
                _muzzleFlash.Play();
            }
        }
    }

    public void Damage(float getDamage)
    {
        _healthSlider.value -= _damageResistance * getDamage * Time.deltaTime;

        if (_healthSlider.value <= 0)
        {

            Instantiate(_enemyExplosion, transform.position, Quaternion.identity);

            EnemyDestroy();
        }
    }

    public void EnemyDestroy()
    {
        if (_agent != null)
        {
            _agent.isStopped = true;
            _agent.velocity = Vector3.zero;
            _agent.enabled = false;
        }

        UIManager.Instance.UpdatePlayerFunds(_reward);
        UIManager.Instance.EnemyDestroyed();
        SpawnManager.Instance.DestroyEnemyByOne(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
