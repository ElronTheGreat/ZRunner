using UnityEngine;

[CreateAssetMenu(menuName = "Level/GameplayElementsData")]
public class ChunkGameplayElementsData : ScriptableObject
{
    public int chunkDifficulty;
    public int chunkObstacleDifficulty;
    public ObstacleDifficulty obstacleDifficultyLevel;
    public GameObject gameplayElementsObject;

    public enum ObstacleDifficulty
    {
        None,
        Low,
        Medium,
        Hard
    }
}
