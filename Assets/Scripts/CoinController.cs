
using UnityEngine;

public class CoinController : MonoBehaviour
{
    public float speed = 5f;
    public int value = 1000;

    void Update()
    {
        // 讓錢幣向下移動
        transform.Translate(
            Vector3.down * speed * Time.deltaTime,
            Space.World
        );

        // 掉出畫面後刪除物件
        if (transform.position.y < -2f)
        {
            Destroy(gameObject);
        }
    }
}
