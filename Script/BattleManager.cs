using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;

    public List<Unit> playerUnits;
    public List<Unit> enemyUnits;
    private List<Unit> turnOrder = new List<Unit>();
    private int currentTurnIndex = 0;

    //public TurnOrderUI turnOrderUI;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        InitializeTurnOrder();
        StartCoroutine(BattleLoop());
    }

    void InitializeTurnOrder()
    {
        // 속도 기반 정렬
        turnOrder = playerUnits.Concat(enemyUnits).OrderByDescending(u => u.speed).ToList();
        //turnOrderUI.UpdateTurnOrder(turnOrder);
    }

    IEnumerator BattleLoop()
    {
        while (true)
        {
            Unit currentUnit = turnOrder[currentTurnIndex];
            //
            //turnOrderUI.HighlightCurrent(currentUnit);

            Debug.Log($"현재 턴: {currentUnit.unitName}");

            yield return StartCoroutine(currentUnit.TakeTurn());

            currentTurnIndex = (currentTurnIndex + 1) % turnOrder.Count;
        }
    }
}
