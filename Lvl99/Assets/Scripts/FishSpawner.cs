using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] fishPrefab;
    Dolphing dolphin;
    Vector2 randomPosition;
    [SerializeField] float delay = 10f;
    float nextTime = 0f;
    void Start()
    {
        dolphin = FindObjectOfType<Dolphing>();
    }
    void Update()
    {
        transform.position = dolphin.transform.position;
        nextTime += Time.deltaTime;
        if (nextTime > delay)
        {
            nextTime = 0f;
            SpawnFish();
        }
    }

    void SpawnFish()
    {
        randomPosition = Random.insideUnitCircle * 3;
        int index = Random.Range(0, 100);
        if (index >= 30) index = 0;
        else index = 1;
        Instantiate(fishPrefab[index], randomPosition, Quaternion.identity);
    }

}
