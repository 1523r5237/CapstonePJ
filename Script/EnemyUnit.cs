using UnityEngine;
using System.Collections;
using System.Linq;

public class EnemyUnit : Unit
{
    public int attackPower = 8;

    public override IEnumerator TakeTurn()
    {
        Debug.Log($"{unitName}의 턴 시작 (AI)");

        yield return new WaitForSeconds(1f);

        var alivePlayers = BattleManager.Instance.playerUnits.Where(p => p.currentHP > 0).ToList();
        if (alivePlayers.Count > 0)
        {
            var target = alivePlayers[Random.Range(0, alivePlayers.Count)];
            Debug.Log($"{unitName} -> {target.unitName} 공격!");
            target.TakeDamage(attackPower);
        }

        yield return new WaitForSeconds(0.5f);

    }

        public Character GetCharacterData()
    {
        return new Character
        {
            name = this.unitName,
            maxHealth = this.maxHP,
            currentHealth = this.currentHP,
            attack = this.attackPower,
            speed = this.speed
        };
    }
}
