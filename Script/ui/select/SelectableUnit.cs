using UnityEngine;

public class SelectableUnit : MonoBehaviour
{
    public GameObject selectionIndicator; // 선택 효과 등
    public Unit unitScript;               // PlayerUnit/EnemyUnit 연결

    private bool isSelected = false;

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (selectionIndicator != null)
            selectionIndicator.SetActive(selected);
    }
}
