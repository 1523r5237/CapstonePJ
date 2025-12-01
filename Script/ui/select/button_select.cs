using UnityEngine;
using UnityEngine.UI;

public class UnitSelectButton : MonoBehaviour
{
    public SelectionManager selectionManager;  // 씬의 SelectionManager 오브젝트 드래그
    public SelectableUnit myUnit;              // 내 위/옆의 SelectableUnit 오브젝트 드래그

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnSelectThisUnit);
    }

    void OnSelectThisUnit()
    {
        if (selectionManager != null && myUnit != null)
            selectionManager.SelectUnit(myUnit);
    }
}
