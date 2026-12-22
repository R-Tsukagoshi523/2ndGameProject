using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject hitboxPrefab;
    [SerializeField] private Transform hitboxSpawnPoint;

    [Header("Attack")]
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField, Min(0f)] private float hitboxStartDelay = 0.12f;
    [SerializeField, Min(0.01f)] private float hitboxDuration = 0.18f;
    [SerializeField, Min(0.01f)] private float attackCooldown = 0.4f;

    private bool isAttacking;
    private float nextAttackTime;
    private void Update()
    {
        // PlayStation の■ / Xbox の X に相当する左側のフェイスボタン
        if (Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    private void TryAttack()
    {
        if (isAttacking || Time.time < nextAttackTime) return;
        if (animator == null || hitboxPrefab == null || hitboxSpawnPoint == null)
        {
            Debug.LogError("PlayerAttack: Animator、Hitbox Prefab、Hitbox Spawn Point を設定してください。", this);
            return;
        }
        Debug.Log("プレイヤーが攻撃しました！", this);
        animator.SetTrigger(attackTrigger);
        nextAttackTime = Time.time + attackCooldown;
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        if (hitboxStartDelay > 0f)
            yield return new WaitForSeconds(hitboxStartDelay);

        GameObject hitbox = Instantiate(hitboxPrefab, hitboxSpawnPoint.position, hitboxSpawnPoint.rotation);
        hitbox.transform.SetParent(hitboxSpawnPoint, true);
        yield return new WaitForSeconds(hitboxDuration);

        if (hitbox != null) Destroy(hitbox);
        isAttacking = false;
    }
}
