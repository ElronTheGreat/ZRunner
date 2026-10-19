using UnityEngine;

public class LevelDifficultyService : MonoBehaviour
{
    [SerializeField] private int difficultyAccumulation = 3;
    [SerializeField] private int obstaleDifficultyAccumulation = 3;
    [SerializeField] private ChunkGameplayElementsData emptyChunkGameplayElementsData;
    private int currentAvailableDifficulty; //accumulates over time, substructs with hard chunks 
    private int currentAvailableObstacleDifficulty;
    private ChunkGameplayElementsData lastChunkGameplayElementsData;

    private void Start()
    {
        lastChunkGameplayElementsData = emptyChunkGameplayElementsData;
    }

    public void UpdateContext(LevelChunk newChunk)
    {
        ChunkGameplayElementsData newGameplayElementsData = newChunk.GetGameplayElementsData();

        if (newGameplayElementsData == null)
            newGameplayElementsData = emptyChunkGameplayElementsData;

        currentAvailableDifficulty -= newGameplayElementsData.chunkDifficulty;
        currentAvailableObstacleDifficulty -= newGameplayElementsData.chunkObstacleDifficulty;

        lastChunkGameplayElementsData = newGameplayElementsData;
        currentAvailableDifficulty += difficultyAccumulation;
        currentAvailableObstacleDifficulty += obstaleDifficultyAccumulation;
    }

    public ChunkSpawnContext BuildContext()
    {
        return new ChunkSpawnContext
        {
            availableDifficulty = currentAvailableDifficulty,
            availableObstacleDifficulty = currentAvailableObstacleDifficulty,
            hardObstaclesOnPreviousChunk = 
                lastChunkGameplayElementsData.obstacleDifficultyLevel == ChunkGameplayElementsData.ObstacleDifficulty.Hard
        };
    }
}