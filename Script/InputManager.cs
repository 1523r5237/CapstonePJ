using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    private PlayerUnit activePlayer;

    void Awake()
    {
        Instance = this;
    }

    public void EnableInputFor(PlayerUnit player)
    {
        activePlayer = player;
    }

    public void DisableInput()
    {
        activePlayer = null;
    }

    void Update()
    {
        if (activePlayer == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                EnemyUnit enemy = hit.collider.GetComponent<EnemyUnit>();
                if (enemy != null)
                {
                    activePlayer.OnTargetSelected(enemy);
                }
            }
        }
    }
}
