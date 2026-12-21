using UnityEngine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    private int Score = 0;
    private float Timer = 60;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ModifyScore(int amount)
    {
        Score += amount;
    }

    public void StartGame()
    {
        
    }
    public void EndGame()
    {
        
    }
}
