using UnityEngine;

public class SplashSpawner : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private Rigidbody2D bubblePrefab;
    [SerializeField] private Rigidbody2D dropletPrefab;
    [SerializeField] private int spawnCount = 4;
    [SerializeField] private float minForce = 2.5f;
    [SerializeField] private float maxForce = 5f;
    [SerializeField] private float lifetime = 1.6f;

    private void OnEnable()
    {
        carWash.OnSpotCleaned += SpawnSplash;
    }

    private void OnDisable()
    {
        carWash.OnSpotCleaned -= SpawnSplash;
    }

    private void SpawnSplash(Vector3 position, WashTool tool)
    {
        Rigidbody2D prefab = tool == WashTool.Sponge ? bubblePrefab :
                             tool == WashTool.Water ? dropletPrefab : null;

        if (prefab == null)
            return;

        for (int i = 0; i < spawnCount; i++)
        {
            Rigidbody2D body = Instantiate(prefab, position, Quaternion.identity);
            Vector2 direction = new Vector2(Random.Range(-0.8f, 0.8f), Random.Range(0.5f, 1.2f)).normalized;
            body.AddForce(direction * Random.Range(minForce, maxForce), ForceMode2D.Impulse);
            Destroy(body.gameObject, lifetime);
        }
    }
}
