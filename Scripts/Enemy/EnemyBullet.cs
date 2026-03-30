using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField]
    private float _speed = 30f;

    [SerializeField]
    private Transform _target;

    private float _damage;

    [SerializeField]
    private float _lifeTime = 3f; //bullet lifeime after launch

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

    public void SetTarget(Transform enemy, float towerDamage = 0)
    {
        if (enemy == null)
            return;

        _damage = towerDamage;
        _target = enemy;

        Vector3 direction = (_target.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    void Update()
    {
        if (_target != null)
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
        if (other.CompareTag("MissileTower") || other.CompareTag("TurretTower"))
        {
            ITower damage = other.GetComponent<ITower>();

            if (damage != null)
            {
                damage.Damage(_damage);
            }

            DestroyShell();
        }
    }

    public void DestroyShell()
    {
        Destroy(gameObject);
    }
}
