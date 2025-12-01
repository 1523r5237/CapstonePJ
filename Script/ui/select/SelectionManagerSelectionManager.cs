using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public SelectableUnit selectedUnit;        // 현재 선택된 유닛
    public CharacterInfoUI characterInfoUI;    // 아래쪽 UI

    public void SelectUnit(SelectableUnit unit)
    {
        if (selectedUnit != null)
            selectedUnit.SetSelected(false);

        selectedUnit = unit;

        if (selectedUnit != null)
            selectedUnit.SetSelected(true);

        RefreshSelectedUnitUI();   // 선택 시 한 번 갱신
    }

    public void RefreshSelectedUnitUI()
    {
        if (selectedUnit == null || characterInfoUI == null || selectedUnit.unitScript == null)
            return;

        Character data = GetCharacterFromUnit(selectedUnit.unitScript);
        if (data != null)
            characterInfoUI.UpdateCharacterInfo(data);
    }

    Character GetCharacterFromUnit(Unit unit)
    {
        if (unit is PlayerUnit p) return p.GetCharacterData();
        if (unit is EnemyUnit e)  return e.GetCharacterData();
        return null;
    }
}
