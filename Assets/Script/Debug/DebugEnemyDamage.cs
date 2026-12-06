using UnityEngine;

public class DebugEnemyDamage : MonoBehaviour
{
    private const int DamageAmount = 99;

    [ContextMenu("Deal 99 Damage to Enemy")]
    public void DamageEnemy()
    {
        if (!Application.isPlaying) return;

        EntityInstance enemy = FindFirstObjectByType<GameLoopData>()?.enemy;
        if (enemy == null || enemy.currHp <= 0) return;

        enemy.currHp = Mathf.Max(0, enemy.currHp - DamageAmount);
    }
}
