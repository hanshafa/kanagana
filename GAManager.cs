using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GAManager : MonoBehaviour
{
    [Header("Parameters")]
    [SerializeField] private int basePopulationSize = 5;
    [SerializeField] public int totalGenerations = 50;

    [SerializeField] private float crossoverRate;
    [SerializeField] private float mutationRate;
    private string currentScenarioName;
    private int currentScenarioIndex = 0; // 0 = A, 1 = B, 2 = C

    private Dictionary<(int generation, int replication), List<NPCChromosome>> ALL_INDIVIDUALS_DATA =
        new Dictionary<(int, int), List<NPCChromosome>>();

    [Header("Replication Settings")]
    [SerializeField] private int totalReplications = 30;

    [Header("References")]
    [SerializeField] private SimulationEngine simEngine;

    private List<NPCChromosome> currentPopulation = new List<NPCChromosome>();
    private int[,] maxFitnessDataMatrix;
    private int[,] bestIndividualErrorsMatrix;

    void Start()
    {
        StartCoroutine(RunExperiment());
    }

    private System.Collections.IEnumerator RunExperiment()
    {
        for (currentScenarioIndex = 0; currentScenarioIndex < 3; currentScenarioIndex++)
        {
            ConfigureScenario(currentScenarioIndex);
            Debug.Log($"=== MEMULAI EKSPERIMEN: {currentScenarioName} ===");

            maxFitnessDataMatrix = new int[totalGenerations + 1, totalReplications + 1];
            bestIndividualErrorsMatrix = new int[totalGenerations + 1, totalReplications + 1];
            ALL_INDIVIDUALS_DATA.Clear();

            for (int rep = 1; rep <= totalReplications; rep++)
            {
                int currentGeneration = 1;
                Initialisation();

                while (currentGeneration <= totalGenerations)
                {
                    int peakFitness = EvaluateCurrentGeneration(currentGeneration, rep);
                    maxFitnessDataMatrix[currentGeneration, rep] = peakFitness;

                    List<NPCChromosome> snapshotPopulasi = new List<NPCChromosome>();
                    foreach (var chrom in currentPopulation)
                    {
                        snapshotPopulasi.Add(new NPCChromosome((int[])chrom.genes.Clone())
                        {
                            fitness = chrom.fitness,
                        });
                    }
                    ALL_INDIVIDUALS_DATA.Add((currentGeneration, rep), snapshotPopulasi);

                    if (currentGeneration == totalGenerations) break;

                    CreateNextGeneration();
                    currentGeneration++;
                }

                yield return null;
            }
            SaveCompleteResultsToCSV();

            Debug.Log($"=== SELESAI: {currentScenarioName} ===");
        }
    }

    private void ConfigureScenario(int index)
    {
        switch (index)
        {
            case 0:
                currentScenarioName = "Skenario_A";
                mutationRate = 0.06f;
                crossoverRate = 0.9f;
                break;
            case 1:
                currentScenarioName = "Skenario_B";
                mutationRate = 0.1f;
                crossoverRate = 0.6f;
                break;
            case 2:
                currentScenarioName = "Skenario_C";
                mutationRate = 0.08f;
                crossoverRate = 0.75f;
                break;
        }
    }

    void Initialisation()
    {
        currentPopulation.Clear();
        List<NPCChromosome> baseChromosomes = new List<NPCChromosome>();

        for (int i = 0; i < basePopulationSize; i++)
        {
            baseChromosomes.Add(new NPCChromosome(5));
        }

        List<NPCChromosome> oppositeChromosomes = new List<NPCChromosome>();
        foreach (var baseChrom in baseChromosomes)
        {
            oppositeChromosomes.Add(baseChrom.GetOpposite());
        }

        currentPopulation.AddRange(baseChromosomes);
        currentPopulation.AddRange(oppositeChromosomes);
    }

    int EvaluateCurrentGeneration(int gen, int rep)
    {
        int highestFitness = -1;
        int errorOfBestIndividual = 0;

        for (int i = 0; i < currentPopulation.Count; i++)
        {
            int score = simEngine.RunBattleSimulation(currentPopulation[i].genes);

            currentPopulation[i].fitness = score;

            if (score > highestFitness)
            {
                highestFitness = score;
            }
        }
        bestIndividualErrorsMatrix[gen, rep] = errorOfBestIndividual;

        return highestFitness;
    }

    void CreateNextGeneration()
    {
        List<NPCChromosome> nextGenerationPool = new List<NPCChromosome>();

        while (nextGenerationPool.Count < basePopulationSize)
        {
            NPCChromosome parentA = TournamentSelect(2);
            NPCChromosome parentB = TournamentSelect(2);

            int[] childGenes = new int[5];

            // crossover
            if (Random.value < crossoverRate)
            {
                int crossoverPoint = Random.Range(1, 5);
                for (int i = 0; i < 5; i++)
                {
                    childGenes[i] = (i < crossoverPoint) ? parentA.genes[i] : parentB.genes[i];
                }
            }
            else
            {
                childGenes = (int[])parentA.genes.Clone();
            }

            // mutation
            for (int i = 0; i < 5; i++)
            {
                if (Random.value < mutationRate)
                {
                    childGenes[i] = Random.Range(0, 4);
                }
            }

            nextGenerationPool.Add(new NPCChromosome(childGenes));
        }

        currentPopulation = nextGenerationPool;
    }

    NPCChromosome TournamentSelect(int tournamentSize)
    {
        int bestSeat = Random.Range(0, currentPopulation.Count);
        for (int i = 1; i < tournamentSize; i++)
        {
            int challenger = Random.Range(0, currentPopulation.Count);
            if (currentPopulation[challenger].fitness > currentPopulation[bestSeat].fitness)
            {
                bestSeat = challenger;
            }
        }
        return currentPopulation[bestSeat];
    }

    void SaveCompleteResultsToCSV()
    {
        string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string fileName = $"{currentScenarioName}.csv";
        string filePath = Path.Combine(Application.dataPath, "../" + fileName);

        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.WriteLine("Replication,Generation,Individual,Fitness_Score, Gene");

            for (int r = 1; r <= totalReplications; r++)
            {
                for (int g = 1; g <= totalGenerations; g++)
                {
                    if (ALL_INDIVIDUALS_DATA.TryGetValue((g, r), out List<NPCChromosome> individuals))
                    {
                        for (int i = 0; i < individuals.Count; i++)
                        {
                            NPCChromosome chrom = individuals[i];

                            string formattedGenes = $"[{chrom.genes[0]},{chrom.genes[1]},{chrom.genes[2]},{chrom.genes[3]},{chrom.genes[4]}]";

                            writer.WriteLine($"{r},{g},{i},{chrom.fitness},{formattedGenes}");
                        }
                    }
                }
            }
        }
        Debug.Log($"Complete data saved to {filePath}");
    }
}