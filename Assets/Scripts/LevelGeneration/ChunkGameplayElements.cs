using UnityEngine;

public class ChunkGameplayElements : MonoBehaviour
{
    //enemy spawners
    //...

    [Header("GizmosSettings")]
    [SerializeField] private Vector2 size = new Vector2(11, 11);
    [SerializeField] private Color color = new Color(0, 1, 0, 0.25f);

    private void Start()
    {
        //chunk initialization (enemy spawners / pickUps)
    }

    //~public void Init(LevelContext)

    //GameplayElements Zone(for prefab editing)
    private void OnDrawGizmos()
    {
        Gizmos.color = color;
        Gizmos.DrawWireCube(transform.position, size);
    }
}
