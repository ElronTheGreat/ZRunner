using UnityEngine;

public class ChunkSpawnContext
{
    //All necessary data for chunk to choose a right gameplay elements

    public int availableDifficulty; //accumulates over time, substructs with hard chunks 
    public int availableObstacleDifficulty;
    public bool hardObstaclesOnPreviousChunk;

    //...
}
