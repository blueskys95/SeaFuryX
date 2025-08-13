using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TileController : MonoBehaviour
{ 
    [SerializeField] private GameObject[] tilePrefabs;
    [SerializeField] private float tileRespawnPoint = 0.0f;
    [SerializeField] private float tileLength = 16.0f;
    [SerializeField] private int numberOfTiles = 3;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float preventSinkhole = 100f;
    [SerializeField] private float scrollSpeed = 5.0f;
    private List<GameObject> activeTiles = new List<GameObject>();

    [SerializeField] private GameObject[] monsterPrefabs;

    private void Start()
    {
        for (int index = 0; index < numberOfTiles; index++)
        {
            SpawnTile(Random.Range(0, tilePrefabs.Length));
        }
    }

    private void Update()
    {
        //if (tileRespawnPoint - PlayerTransform.position.x < preventSinkhole)                    // 플레이어위치를기준으로타일을추가생성하고오래된타일을재배치
        if(playerTransform.position.x - preventSinkhole > tileRespawnPoint - (numberOfTiles * tileLength))
        {
            //SpawnTile(Random.Range(0, tilePrefabs.Length));
            RepositionTile();                                   // 타일재배치
        }
    }

    private void SpawnTile(int tileIndex)
    {
        Vector3 spawnPosition = Vector3.right * tileRespawnPoint;                // 타일생성위치설정
        GameObject tile = Instantiate(tilePrefabs[tileIndex], spawnPosition, Quaternion.identity);
        activeTiles.Add(tile);
        tileRespawnPoint += tileLength;

        SpawnMonstersForTile(tile);
    }

    private void RepositionTile()
    {
        GameObject oldestTile = activeTiles[0];         // 가장오래된타일을재사용하여앞으로이동
        activeTiles.RemoveAt(0);

        Transform monsterRoot = oldestTile.transform.Find("MonsterSpawnPoints");
        if (monsterRoot != null)
        {
            //foreach (Transform child in monsterRoot)
            //{
            //    foreach (Transform monster in child)
            //    {
            //        //Poolable poolable = monster.GetComponent<Poolable>();
            //        //if (poolable != null && poolable.IsUsing)
            //        //    Managers.Pool.Push(poolable);
            //        Destroy(monster.gameObject); // 몬스터 제거
            //    }
            //}
            foreach (Transform child in monsterRoot)
            {
                List<GameObject> monstersToDestroy = new List<GameObject>();

                foreach (Transform monster in child)
                {
                    monstersToDestroy.Add(monster.gameObject);
                }

                foreach (GameObject monster in monstersToDestroy)
                {
                    Destroy(monster);
                }
            }
        }

        oldestTile.transform.position = transform.right * tileRespawnPoint;              
        tileRespawnPoint += tileLength;
        activeTiles.Add(oldestTile);               

        SpawnMonstersForTile(oldestTile);
    }

    private void SpawnMonstersForTile(GameObject tile)
    {
        Transform root = tile.transform.Find("MonsterSpawnPoints");
        if (root == null) return;

        foreach(Transform point in root)
        {
            int index = Random.Range(0, monsterPrefabs.Length);
            GameObject monster = Instantiate(monsterPrefabs[index], point.position, Quaternion.identity);
            monster.transform.position = point.position;
            monster.transform.SetParent(point);
        }
    }

    public void SetPlayerTransform(Transform newTarget)
    {
        playerTransform = newTarget;
    }
}
