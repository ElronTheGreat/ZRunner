using System.Collections.Generic;
using UnityEngine;

public class LevelGeneration : MonoBehaviour
{
    [SerializeField] private GameObject defaultRoadChunk;
    [SerializeField] private GameObject safeRoadChunk;
    [SerializeField] private float distanceBetweenChunks = 7f;
    [SerializeField] private float roadScrollSpeed = 1f;
    [SerializeField] private int maxLoadedChunks = 4;
    [SerializeField] private int levelMaxLength = 20;
    [SerializeField] private Transform roadChunksParent;
    [SerializeField] private LevelDifficultyService levelDifficultyService;

    private Queue<GameObject> loadedRoadChunks = new Queue<GameObject>();
    private int spawnedChunksNum;
    private float lastRoadYPos;
    private Vector2 lastRoadChunkPos;

    private void Start()
    {
        lastRoadChunkPos = transform.position;
        lastRoadYPos = transform.position.y;

        while (loadedRoadChunks.Count < 3)
            SpawnRoadChunk(safeRoadChunk);

        while (loadedRoadChunks.Count < maxLoadedChunks)
            SpawnRoadChunk();
    }

    private void Update()
    {
        transform.Translate(Vector3.down * (roadScrollSpeed * Time.deltaTime));

        if ((lastRoadYPos - transform.position.y) > distanceBetweenChunks && spawnedChunksNum < levelMaxLength)
        {
            SpawnRoadChunk();
            lastRoadYPos -= distanceBetweenChunks;
        }
    }

    private void SpawnRoadChunk(GameObject roadChunk = null)
    {
        if(roadChunk == null)
            roadChunk = defaultRoadChunk;

        GameObject newRoadChunk = Instantiate(roadChunk, roadChunksParent);
        newRoadChunk.transform.localPosition = lastRoadChunkPos;

        LevelChunk chunkData = newRoadChunk.GetComponent<LevelChunk>();
        chunkData.Build(levelDifficultyService.BuildContext());
        
        if (roadChunk != null)
            levelDifficultyService.UpdateContext(chunkData);

        loadedRoadChunks.Enqueue(newRoadChunk);

        if(loadedRoadChunks.Count > maxLoadedChunks)
            Destroy(loadedRoadChunks.Dequeue(), 0.5f);

        lastRoadChunkPos += new Vector2(0f, distanceBetweenChunks);
        spawnedChunksNum++;
    }
}
