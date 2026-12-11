
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameRound round;
    [SerializeField] private AudioSource coinAudio;
    [SerializeField] private AudioClip coinPickup;

    public float speed = 10f;
    public float minX = -11f;
    public float maxX = 11f;

    void Update()
    {
        if (round != null && round.IsOver)
            return;

        float move = ReadMovement();

        // 更新角色位置
        Vector3 pos = transform.position;

        pos.x += move * speed * Time.deltaTime;

        // 限制角色移動範圍
        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.position = pos;
    }

    private static float ReadMovement()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                continue;

            return touch.position.x < Screen.width * 0.5f ? -1f : 1f;
        }

        bool left = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
        bool right = Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);
        return (right ? 1f : 0f) - (left ? 1f : 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out CoinController coin))
            return;

        if (round != null && !round.TryAddMoney(coin.value))
            return;

        // 在本幀結束前停用碰撞，避免同一枚錢幣重複計分。
        other.enabled = false;
        if (coinAudio != null && coinPickup != null)
            coinAudio.PlayOneShot(coinPickup);

        Destroy(coin.gameObject);
    }
}
