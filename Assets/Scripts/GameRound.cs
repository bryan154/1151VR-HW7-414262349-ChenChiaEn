using TMPro;
using UnityEngine;

public class GameRound : MonoBehaviour
{
    private const int DurationSeconds = 30;

    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject gameOverMessage;

    private double endTime;
    private int money;
    private int displayedSeconds;

    public bool IsOver => Time.timeAsDouble >= endTime;

    private void Awake()
    {
        endTime = Time.timeAsDouble + DurationSeconds;
        moneyText.text = "Money: $0";
        displayedSeconds = DurationSeconds;
        timerText.text = $"Timer: {displayedSeconds} s";
        gameOverMessage.SetActive(false);
    }

    private void Update()
    {
        int seconds = Mathf.CeilToInt((float)System.Math.Max(0d, endTime - Time.timeAsDouble));
        if (seconds == displayedSeconds)
            return;

        displayedSeconds = seconds;
        timerText.text = $"Timer: {seconds} s";

        if (seconds == 0)
            gameOverMessage.SetActive(true);
    }

    public bool TryAddMoney(int amount)
    {
        if (IsOver)
            return false;

        money += amount;
        moneyText.text = $"Money: ${money}";
        return true;
    }
}
