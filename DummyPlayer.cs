using UnityEngine;

public class DummyPlayer : MonoBehaviour
{
    private int turnCount = 0;

    public int GetFixedAction()
    {
        turnCount++;

        int modTurn = turnCount % 5;

        if (modTurn == 1) return 1; // Light Attack
        if (modTurn == 2) return 0; // Heavy Attack
        if (modTurn == 3) return 2; // Defend
        if (modTurn == 4) return 1; // Light Attack
        return 3;                   // Heal
    }
}
