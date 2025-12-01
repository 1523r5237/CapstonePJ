using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TurnOrderUI : MonoBehaviour
{
    public Transform container;
    public GameObject turnIconPrefab;

    private List<Image> icons = new List<Image>();

    public void UpdateTurnOrder(List<Unit> order)
    {
        foreach (Transform child in container)
            Destroy(child.gameObject);
        icons.Clear();

        foreach (var unit in order)
        {
            GameObject icon = Instantiate(turnIconPrefab, container);
            icon.GetComponentInChildren<Text>().text = unit.unitName;
            icons.Add(icon.GetComponent<Image>());
        }
    }

    public void HighlightCurrent(Unit current)
    {
        for (int i = 0; i < icons.Count; i++)
            icons[i].color = (BattleManager.Instance.playerUnits.Contains(current) && BattleManager.Instance.playerUnits[i] == current) ||
                             (BattleManager.Instance.enemyUnits.Contains(current) && BattleManager.Instance.enemyUnits[i] == current)
                             ? Color.yellow : Color.white;
    }
}
