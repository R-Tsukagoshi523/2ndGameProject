using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSkillAttack : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject hitboxPrefab;
    [SerializeField] private Transform hitboxSpawnPoint;
    [SerializeField] private string skillTrigger = "Skill";
    [SerializeField, Min(0f)] private float hitboxStartDelay = 0.12f;
    [SerializeField, Min(0.01f)] private float hitboxDuration = 0.18f;
    [SerializeField, Min(0f)] private float skillCooldown = 3f;

    private float nextSkillTime;
    private bool skillRunning;
    private GameObject activeHitbox;
    private Coroutine skillRoutine;

    private void Update()
    {
        if (Gamepad.current != null && Gamepad.current.buttonNorth.wasPressedThisFrame)
            TrySkill();
    }

    private void TrySkill()
    {
        if (skillRunning || Time.time < nextSkillTime) return;
        if (animator == null || hitboxPrefab == null || hitboxSpawnPoint == null)
        {
            Debug.LogError("PlayerSkillAttack: Animator、Hitbox Prefab、Spawn Point を設定してください。", this);
            return;
        }

        skillRunning = true;
        nextSkillTime = Time.time + skillCooldown;
        Debug.Log("スキルを発動しました！", this);
        animator.SetTrigger(skillTrigger);
        skillRoutine = StartCoroutine(SkillRoutine());
    }

    private IEnumerator SkillRoutine()
    {
        if (hitboxStartDelay > 0f)
            yield return new WaitForSeconds(hitboxStartDelay);

        activeHitbox = Instantiate(hitboxPrefab, hitboxSpawnPoint.position, hitboxSpawnPoint.rotation);
        activeHitbox.transform.SetParent(hitboxSpawnPoint, true);
        yield return new WaitForSeconds(hitboxDuration);

        if (activeHitbox != null) Destroy(activeHitbox);
        activeHitbox = null;
        skillRunning = false;
        skillRoutine = null;
    }

    private void OnDisable()
    {
        if (skillRoutine != null) StopCoroutine(skillRoutine);
        if (activeHitbox != null) Destroy(activeHitbox);
        skillRoutine = null;
        activeHitbox = null;
        skillRunning = false;
    }
}
