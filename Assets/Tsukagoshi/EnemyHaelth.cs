using UnityEngine;

// 動作確認用の敵HPサンプル。既存の敵HPスクリプトがある場合は、こちらを使わず
// PlayerAttackHitbox から既存のダメージ関数を呼ぶように変更してください。
public class EnemyHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int hp = 30;

    public void TakeDamage(int amount)
    {
        hp -= amount;
        Debug.Log($"{name} が {amount} ダメージを受けた (残り HP: {hp})", this);
        if (hp <= 0) Destroy(gameObject);
    }
}