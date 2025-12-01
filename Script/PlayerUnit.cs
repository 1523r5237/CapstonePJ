using UnityEngine;
using System.Collections;

public class PlayerUnit : Unit
{
    public int attackPower = 10;
    private bool actionComplete = false;
    private EnemyUnit selectedTarget;
    public CharacterEffect Effect;


    public override IEnumerator TakeTurn()
    {
        Debug.Log($"{unitName}의 턴 시작");
        actionComplete = false;

        // 현재 턴인 유닛만 입력 허용
        InputManager.Instance.EnableInputFor(this);

        while (!actionComplete)
        {
            yield return null;
        }

        Debug.Log($"{unitName}의 턴 종료");
        InputManager.Instance.DisableInput();
    }

    public void OnTargetSelected(EnemyUnit target)

    {
        selectedTarget = target;
        StartCoroutine(Attack());
    }

    IEnumerator Attack()
    {
        Debug.Log($"{unitName} -> {selectedTarget.unitName} 공격!");
        yield return StartCoroutine(Effect.PlayAttackMotion());
        Debug.Log("PlayAttackMotion 완료!");
        selectedTarget.TakeDamage(attackPower);
        yield return new WaitForSeconds(0.5f);
        actionComplete = true;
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
