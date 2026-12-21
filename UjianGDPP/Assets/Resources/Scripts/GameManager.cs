using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    private int Score = 0;
    private int Timer = 60;
    [SerializeField] private TMP_Text ScoreText;
    [SerializeField] private TMP_Text TimerText;
    private bool paused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartGame();
    }

    // Update is called once per frame
    void Update()
    {
        ScoreText.text = "Score: " + Score;
        TimerText.text = "Timer: " + Timer;
    }

    public void ModifyScore(int amount)
    {
        Score += amount;
    }

    public void StartGame()
    {
        ReduceTimer();
    }
    public void EndGame()
    {
        
    }

    private async Task ReduceTimer()
    {
        while (Timer > 0)
        {
            await Task.Delay(1000);
            if (paused)
            {
                return;
            }
            Timer -= 1;
        }
        if (Timer <= 0)
        {
            EndGame();
        }
    }
}
