
using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [SerializeField] private GameRound round;

    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject copperPrefab;

    public float interval = 0.8f;
    public float speed = 5f;

    [Range(0f, 1f)]
    public float goldRate = 0.1f;

    [Range(0f, 1f)]
    public float silverRate = 0.3f;

    public float minX = -12.4f;
    public float maxX = 12.4f;
    public float spawnY = 12f;

    private float delta = 0f;

    void Update()
    {
        if (round != null && round.IsOver)
            return;

        delta += Time.deltaTime;

        if (delta >= interval)
        {
            delta = 0f;
            SpawnCoin();
        }
    }

    void SpawnCoin()
    {
        float rate = Random.value;

        GameObject prefab;

        // 決定要產生哪一種錢幣
        if (rate < goldRate)
        {
            prefab = goldPrefab;
        }
        else if (rate < goldRate + silverRate)
        {
            prefab = silverPrefab;
        }
        else
        {
            prefab = copperPrefab;
        }

        // 隨機決定掉落位置
        float x = Random.Range(minX, maxX);

        Vector3 pos = new Vector3(x, spawnY, 0f);

        // 產生錢幣，保留原本的旋轉角度
        GameObject coin = Instantiate(
            prefab, pos, prefab.transform.rotation
        );

        // 設定錢幣掉落速度
        coin.GetComponent<CoinController>().Initialize(round, speed);
    }
}
