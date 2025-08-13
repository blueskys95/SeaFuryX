using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSquadSpawnerTrigger : MonoBehaviour
{
    public MonsterSquadSpawner spawner;
    public float spawnInterval = 8f;
    float _lastSpawnTime = 0f;

    void Update()
    {
        if(Time.time - _lastSpawnTime >= spawnInterval)
        {
            _lastSpawnTime = Time.time;
            spawner.SpawnSquad();
        }
    }
}
