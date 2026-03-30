using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerShell : MonoBehaviour
{
    [SerializeField]
    private float _speed = 30f;

    private Transform _target;

    private float _damage;

    [SerializeField]
    private float _lifeTime = 1.5f; //bullet lifeime after launch

    [SerializeField]
    private GameObject _hitParticale;
    
    private void OnEnable()
    {
        Invoke("DestroyShell", _lifeTime);
    }

    private void OnDisable()
    {
        CancelInvoke();
        _target = null;
        _damage = 0f;
    }

    public void SetTarget(Transform enemy, float enemyDamage = 0)
    {
        if (enemy == null)
            return;

        _damage = enemyDamage;
        _target = enemy;

        Vector3 direction = (_target.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    void Update()
    {
        if (_target != null && _target.gameObject.activeInHierarchy)
        {
            Vector3 dir = (_target.position - transform.position).normalized;
            transform.Translate(dir * _speed * Time.deltaTime, Space.World);

            transform.rotation = Quaternion.LookRotation(dir);
        }
        else
        {
            transform.Translate(Vector3.forward * _speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            IEnemy damage = other.GetComponent<IEnemy>();

            if (damage != null)
            {
                
                damage.Damage(_damage);
            }
            DestroyShell();
        }
    }

    public void DestroyShell()
    {
        Instantiate(_hitParticale, transform.position, Quaternion.identity, transform.parent);
        Destroy(gameObject);
    }

    /*
    public void ReturnToPool()
    {
        BulletPooling.Instance.ReturnBullet(gameObject);
    }
    */
}
