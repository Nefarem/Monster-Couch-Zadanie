using UnityEngine;
using Random = UnityEngine.Random;

public class GameplayController : MonoBehaviour
{
    [SerializeField] private Player playerPrefab;
    [SerializeField] private Enemy enemyPrefab;

    [Space]
    [Header("Gameplay settings")]
    [SerializeField]
    [Min(1)]
    private int enemyCount;
    
    private void Start()
    {
        SpawnActors();
    }

    private void SpawnActors()
    {
        const string SPAWNED_OBJECTS_NAME = "SpawnedObjects";
        
        var spawnedObjectsContainer = GameObject.Find(SPAWNED_OBJECTS_NAME);
        
        var player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
        player.transform.SetParent(spawnedObjectsContainer.transform);
        
        var worldRect = ScreenBounds.WorldRect;
        
        for (var i = 0; i < enemyCount; i++)
        {
            var enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            
            var x = Random.Range(worldRect.xMin + enemy.GetRadius, worldRect.xMax - enemy.GetRadius);
            var y = Random.Range(worldRect.yMin + enemy.GetRadius, worldRect.yMax - enemy.GetRadius);
            
            enemy.transform.position = new Vector3(x, y);
            enemy.transform.SetParent(spawnedObjectsContainer.transform);
        }
    }
}
