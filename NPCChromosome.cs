using UnityEngine;

public class NPCChromosome
{
    public int[] genes;
    public float fitness;
    public int length;
    public int penaltycount;

    public NPCChromosome(int length)
    {
        this.length = length;
        genes = new int[length];
        for (int i = 0; i < length; i++)
            genes[i] = Random.Range(0, 4);
        fitness = 0f;
    }

    public NPCChromosome(int[] existingGenes)
    {
        length = existingGenes.Length;
        genes = (int[])existingGenes.Clone();
        fitness = 0f;
    }

    public NPCChromosome GetOpposite()
    {
        int[] oppositeGenes = new int[length];
        for (int i = 0; i < length; i++)
            oppositeGenes[i] = 3 - genes[i];
        return new NPCChromosome(oppositeGenes);
    }

    public override string ToString()
    {
        return string.Join(", ", genes);
    }
}
