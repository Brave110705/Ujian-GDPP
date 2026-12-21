using System.Diagnostics;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int Score = 0;
    public int Timer = 60;
    [SerializeField] private TMP_Text ScoreText;
    [SerializeField] private TMP_Text TimerText;
    [SerializeField] private TMP_Text Score2Text;
    [SerializeField] private TMP_Text GameOverText;
    [SerializeField] private Image GameOverBlack;
    [SerializeField] private GameObject RetryButton;
    [SerializeField] private Image PauseBlack;
    [SerializeField] private TMP_Text PauseText;
    [SerializeField] private GameObject ResumeButton;
    [SerializeField] private GameObject MenuButton;
    [SerializeField] private AnimalSpawner Spawner;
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
        if (paused || isRunning == false)
        {
            return;
        }

        ScoreText.text = "Score: " + Score;
        Score2Text.text = "Score: " + Score;
        TimerText.text = "Timer: " + Timer;

        if (Input.GetKeyDown(KeyCode.Escape)) {
            Pause();
        }
    }

    public void ModifyScore(int amount)
    {
        Score += amount;
    }

    public void StartGame()
    {
        isRunning = true;
        paused = false;
        ReduceTimer();

        ShowUI1(true);
        ShowUI2(false);
        ShowUI3(false);

        Spawner.SpawnAnimalLoop();
    }
    public void EndGame()
    {
        Spawner.DestroyAnimals();
        SwitchCamera();
        isRunning = false;

        ShowUI1(false);
        ShowUI2(true);
        ShowUI3(false);
    }

    public void RetryGame()
    {
        Score = 0;
        Timer = 60;

        SwitchCamera();
        StartGame();
    }

    public void Pause()
    {
        paused = true;
        isRunning = false;

        ShowUI1(true);
        ShowUI2(false);
        ShowUI3(true);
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
        RetryButton.SetActive(state);
        MenuButton.SetActive(state);
    }

    private void ShowUI3(bool state)
    {
        PauseBlack.enabled = state;
        PauseText.enabled = state;
        ResumeButton.SetActive(state);
        MenuButton.SetActive(state);
    }
}
