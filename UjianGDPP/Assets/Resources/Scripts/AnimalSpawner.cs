using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    [SerializeField] public int SpawnCount = 1;
    [SerializeField] public int SpawnCooldown = 1;
    [SerializeField] public List<GameObject> Animals = new List<GameObject>();
    [SerializeField] public List<Transform> SpawnPoints = new List<Transform>();
    [SerializeField] private GameManager GManager;
    private List<GameObject> spawnedAnimals = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // SpawnAnimalLoop();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnAnimal()
    {
        var index_animal = Random.Range(0,3);
        var index_pos = Random.Range(0,6);

        var animal_spawn = Animals[index_animal];
        var animal_pos = SpawnPoints[index_pos];

        GameObject spawnedAnimal = Instantiate(animal_spawn, animal_pos.position, Quaternion.Euler(0f, 180f, 0f));
        spawnedAnimals.Add(spawnedAnimal);
        //animal_spawn.GManager = GManager;
    }

    public async Task SpawnAnimalLoop()
    {
        while (GManager.Timer > 0)
        {
            await Task.Delay(SpawnCooldown * 1000);
            if (GManager.paused || GManager.isRunning == false || Application.isPlaying == false)
            {
                return;
            }            
            SpawnAnimal();
        }
    }

    public void DestroyAnimals()
    {
        foreach (GameObject animal in spawnedAnimals)
        {
            Destroy(animal);
        }
        spawnedAnimals.Clear();
    }
    
}
