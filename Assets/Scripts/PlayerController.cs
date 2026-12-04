
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public float minX = -11f;
    public float maxX = 11f;

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");

        // 手機觸控
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.position.x < Screen.width / 2f)
                move = -1f;
            else
                move = 1f;
        }

        // 更新角色位置
        Vector3 pos = transform.position;

        pos.x += move * speed * Time.deltaTime;

        // 限制角色移動範圍
        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.position = pos;
    }

void OnTriggerEnter(Collider other)
{
    CoinController coin = other.GetComponent<CoinController>();

    if (coin != null)
    {
        Debug.Log("接到錢幣：" + coin.value + " 元");

        Destroy(other.gameObject);
    }
}

}
