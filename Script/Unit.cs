using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Unit : MonoBehaviour
{
    public string unitName;
    public int maxHP;
    public int currentHP;
    public int speed;

    public HPBar hpBar;                        // 머리 위 체력바
    public SelectionManager selectionManager;  // 씬의 SelectionManager (실시간 UI 갱신용)

    public virtual IEnumerator TakeTurn()
    {
        yield return null;
    }

    public virtual void TakeDamage(int damage)
    {
        // HP 계산
        currentHP = Mathf.Max(currentHP - damage, 0);

        // 머리 위 체력바 갱신
        if (hpBar != null)
            hpBar.UpdateHP(currentHP, maxHP);

        // 이 유닛이 현재 선택된 유닛이면, 아래쪽 UI도 갱신
        if (selectionManager != null &&
            selectionManager.selectedUnit != null &&
            selectionManager.selectedUnit.unitScript == this)
        {
            selectionManager.RefreshSelectedUnitUI();
        }

        // 죽으면 비활성화
        if (currentHP <= 0)
            gameObject.SetActive(false);
    }

    // 아래쪽 UI에 넘길 데이터용
    public virtual Character GetCharacterData()
    {
        return new Character
        {
            name = unitName,
            maxHealth = maxHP,
            currentHealth = currentHP,
            attack = 0,    // 실제 공격력 변수로 바꿔 넣어
            speed = speed
        };
    }
}
