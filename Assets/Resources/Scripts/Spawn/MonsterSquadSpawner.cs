using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSquadSpawner : MonoBehaviour
{
    public GameObject monsterPrefab;
    public int monsterCount = 5;
    public float spacing = 1.5f;
    public Vector3 spawnCenter = new Vector3(-10f, 0f, 0f);
    public Vector3 direction = Vector3.right;
    public float speed = 5f;

    public void SpawnSquad()
    {
        for(int i = 0; i < monsterCount; i++)
        {
            Vector3 spawnPos = spawnCenter + new Vector3(0f, i * spacing, 0f);
            GameObject monster = Instantiate(monsterPrefab, spawnPos, Quaternion.identity);
            var pattern = monster.AddComponent<HorizontalFlyer>();
            pattern.direction = direction;
            pattern.speed = speed;
        }
    }
}
