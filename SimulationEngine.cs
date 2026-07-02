using UnityEngine;

public class SimulationEngine : MonoBehaviour
{
    private int playerMaxHP = 100;
    private int enemyMaxHP = 100;

    //[SerializeField] private int W1 = 1; // Weight for total damage dealt
    //[SerializeField] private int W2 = 1; // Weight for remaining NPC HP
    [SerializeField] private int penaltyValue = 15; // P_penalti weight per failed turn

    public int RunBattleSimulation(int[] npcChromosome)
    {
        int playerHP = playerMaxHP;
        int enemyHP = enemyMaxHP;

        int npcGenePointer = 0;
        int enemyStrongCD = 0;
        int enemyHealCD = 0;

        int totalPenaltyAccumulated = 0;

        bool isPlayerDefending = false;
        bool isEnemyDefending = false;

        GameObject playerObj = new GameObject("SimPlayer");
        DummyPlayer simPlayer = playerObj.AddComponent<DummyPlayer>();

        int roundsPlayed = 0;
        int maxRounds = 20;

        while (playerHP > 0 && enemyHP > 0 && roundsPlayed < maxRounds)
        {
            roundsPlayed++;

            isPlayerDefending = false;
            int playerChoice = simPlayer.GetFixedAction();

            if (playerChoice == 0) enemyHP -= isEnemyDefending ? 15 : 30;
            else if (playerChoice == 1) enemyHP -= isEnemyDefending ? 5 : 10;
            else if (playerChoice == 2) isPlayerDefending = true;
            else if (playerChoice == 3) playerHP = Mathf.Min(playerMaxHP, playerHP + 20);

            if (enemyHP <= 0) break;

            isEnemyDefending = false;
            if (enemyStrongCD > 0) enemyStrongCD--;
            if (enemyHealCD > 0) enemyHealCD--;

            int npcChoice = npcChromosome[npcGenePointer];
            npcGenePointer = (npcGenePointer + 1) % npcChromosome.Length;

            if (npcChoice == 0) // Heavy Attack
            {
                if (enemyStrongCD == 0)
                {
                    enemyStrongCD = 2;
                    playerHP -= isPlayerDefending ? 15 : 30;
                }
                else
                {
                    totalPenaltyAccumulated += penaltyValue;
                }
            }
            else if (npcChoice == 1) // Light Attack
            {
                playerHP -= isPlayerDefending ? 5 : 10;
            }
            else if (npcChoice == 2) // Defend
            {
                isEnemyDefending = true;
            }
            else if (npcChoice == 3) // Heal
            {
                if (enemyHealCD == 0)
                {
                    enemyHealCD = 3;
                    enemyHP = Mathf.Min(enemyMaxHP, enemyHP + 20);
                }
                else
                {
                    totalPenaltyAccumulated += penaltyValue;
                }
            }
        }

        int dmgTotal = playerMaxHP - playerHP;
        int hpSisa = Mathf.Max(0, enemyHP);

        // Fitness calculation
        int fitnessScore = (dmgTotal) + (hpSisa) - totalPenaltyAccumulated;

        if (fitnessScore <= 0) fitnessScore = 1;

        DestroyImmediate(playerObj);
        return fitnessScore;
    }
}
