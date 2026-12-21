using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    public int Score = 0;
    public int Timer = 60;
    [SerializeField] private TMP_Text ScoreText;
    [SerializeField] private TMP_Text TimerText;
    [SerializeField] private TMP_Text Score2Text;
    [SerializeField] private TMP_Text GameOverText;
    [SerializeField] private TMP_Text GameOverBlack;
    public bool paused = false;
    public bool isRunning = true;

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
        ShowUI1(true);
        ShowUI2(false);
    }
    public void EndGame()
    {
        SwitchCamera();
        isRunning = false;
        ShowUI1(false);
        ShowUI2(true);
    }

    private async Task ReduceTimer()
    {
        while (Timer > 0)
        {
            await Task.Delay(1000);
            if (paused || isRunning == false || Application.isPlaying == false)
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

    [SerializeField] private GameObject MainCamera;
    [SerializeField] private GameObject WinCamera;
    private void SwitchCamera()
    {
        if (MainCamera.activeInHierarchy)
        {
            WinCamera.SetActive(true);
            MainCamera.SetActive(false);
        }
        else if (WinCamera.activeInHierarchy)
        {
            MainCamera.SetActive(true);
            WinCamera.SetActive(false);
        }
    }

    private void ShowUI1(bool state)
    {
        ScoreText.enabled = state;
        TimerText.enabled = state;
    }

    private void ShowUI2(bool state)
    {
        Score2Text.enabled = state;
        GameOverText.enabled = state;
        GameOverBlack.enabled = state;
    }
}
