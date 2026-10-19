using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelChunk : MonoBehaviour
{
    [SerializeField] private ChunkBackGroundSet chunkBGVariantsSet;
    [SerializeField] private ChunkGameplayElementsSet gameplayElementsVariantsSet;
    [SerializeField] private ChunkGameplayElementsData defaultGameplayElements;

    private GameObject[] chunkBGVariants;
    private ChunkGameplayElementsData[] gameplayElementsVariants;
    private ChunkGameplayElementsData currentGameplayElementsData;

    private void Awake()
    {
        chunkBGVariants = chunkBGVariantsSet.chunkBackGroundVariants;
        
        if(gameplayElementsVariantsSet != null)
            gameplayElementsVariants = gameplayElementsVariantsSet.chunkGameplayElementsVariants;
    }

    public void Build(ChunkSpawnContext context)
    {
        Instantiate(chunkBGVariants[Random.Range(0, chunkBGVariants.Length)], this.gameObject.transform);

        if (gameplayElementsVariants == null)
            return;

        currentGameplayElementsData = ChooseGameplayElements(context);
        SpawnGameplayElements(currentGameplayElementsData);
    }

    private ChunkGameplayElementsData ChooseGameplayElements(ChunkSpawnContext context)
    {
        var suitableGameplayElements = gameplayElementsVariants
            .Where(elements => elements.chunkDifficulty <= context.availableDifficulty && elements.chunkObstacleDifficulty <= context.availableObstacleDifficulty)
            .ToArray();

        if (context.hardObstaclesOnPreviousChunk)
            suitableGameplayElements.Where(elements => elements.obstacleDifficultyLevel != ChunkGameplayElementsData.ObstacleDifficulty.Hard);

        if (suitableGameplayElements.Length == 0)
            return defaultGameplayElements;

        return suitableGameplayElements[Random.Range(0, suitableGameplayElements.Length)];
    }

    private void SpawnGameplayElements(ChunkGameplayElementsData gameplayElementsData)
    {
        Instantiate(gameplayElementsData.gameplayElementsObject, this.gameObject.transform);
    }

    public ChunkGameplayElementsData GetGameplayElementsData()
        => currentGameplayElementsData;
}
