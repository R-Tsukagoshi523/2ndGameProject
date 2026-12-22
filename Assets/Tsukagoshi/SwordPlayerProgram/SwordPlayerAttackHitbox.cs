using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlayerAttackHitbox : MonoBehaviour
{
    [SerializeField, Min(0)] private int damage = 10;
    private readonly HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
        if (GetComponent<Rigidbody>() == null)
        {
            var body = gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();
        if (enemy == null || !enemy.CompareTag("Enemy") || !hitEnemies.Add(enemy)) return;
        enemy.TakeDamage(damage);
    }
}
