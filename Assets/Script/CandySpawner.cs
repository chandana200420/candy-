using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CandySpawner : MonoBehaviour
{
    [SerializeField] GameObject[] Candies;
    [SerializeField] float maxX;
    public float spawnInterval;
    public static CandySpawner Instance;
    private Coroutine spawnRoutine;

    public  void Awake()
    {
        if (Instance == null)
        {
            Instance = this; 
        }
    }
    void Start()
    {
        // SpawnCandy();
        StartSpawningCandy();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SpawnCandy()
    {
        //Random range obj 0 to length of the candies
        int randspawn = Random.Range(0, Candies.Length);

        //range between the boundary of x maxX
        float randX = Random.Range(-maxX, maxX);
        // in vector3 random of the candy at position randX,positon of y & z is 0
        Vector3 randomPos = new Vector3(randX, transform.position.y, transform.position.z);
  
        //instantiate at the candies array at index of randspawn,randomposition,transform random 
        Instantiate(Candies[randspawn], randomPos, transform.rotation);
    }
    IEnumerator SpawnCandies()
    {
        yield return new WaitForSeconds(2f);

        while (true)
        {
            SpawnCandy();

            yield return new WaitForSeconds(spawnInterval);
        }
    }
    public void StartSpawningCandy()
    {
        spawnRoutine = StartCoroutine(SpawnCandies());
    }
    public void StopSpawningCandy()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }
    }
}
