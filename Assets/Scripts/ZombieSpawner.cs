using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject[] Zombies;
    public Transform SpawnPoint;
    public float maxX;
    public float SpawnRate;
  
    public static ZombieSpawner Instance;
    private void Start()
    {
       StartCoroutine(StartSpawning());
        
     
    }

    public void SpawnZombies()
    {
        int rand = Random.Range(0, Zombies.Length);//selection of Random zombie
        Vector3 spawnPos = SpawnPoint.position;
         spawnPos.x = Random.Range(maxX, -maxX);//selecting a random x-axis position
         
        Instantiate(Zombies[rand], spawnPos, transform.rotation);//Instantiating the zombies
        SFX.Instance?.PlayZombieSpawn();
    }
    public IEnumerator StartSpawning()
    {
        yield return new WaitForSeconds(2f);
        while (true)
        {
            SpawnZombies();
            yield return new WaitForSeconds(SpawnRate);
        }
    }
  
    
}
