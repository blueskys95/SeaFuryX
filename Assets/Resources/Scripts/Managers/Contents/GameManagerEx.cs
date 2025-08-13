using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManagerEx      // 컨텐츠에서 몬스터와 플레이어 관리 위함
{
    GameObject player;
    HashSet<GameObject> monsters = new HashSet<GameObject>();
    HashSet<GameObject> items = new HashSet<GameObject>();

    public Action<int> OnSpawnEvent;

    private Define.State playerState;
    private Define.EvolutionState evolutionState;

    public Define.State PlayerState
    {
        get => playerState;
        set
        {
            playerState = value;
            Debug.Log($"[GameManagerEx] Player State Changed: {playerState}");
        }
    }
    public Define.EvolutionState EvolutionState
    {
        get => evolutionState;
        set
        {
            evolutionState = value;
            Debug.Log($"[GameManagerEx] Player Evolution State Changed: {evolutionState}");
        }
    }
    public GameObject GetPlayer() { return player; }

    public GameObject Spawn(Define.WorldObject type, Vector3 position, string path, Transform parent = null)
    {
        GameObject go = Managers.Resource.Instantiate(path, parent);
        go.transform.position = position;

        switch(type)
        {
            case Define.WorldObject.Monster:
                monsters.Add(go);
                if (OnSpawnEvent != null)
                    OnSpawnEvent.Invoke(1);
                break;
            case Define.WorldObject.Player:
                player = go;
                break;
            case Define.WorldObject.Item:
                items.Add(go);
                break;
        }

        return go;
    }

    public Define.WorldObject GetWorldObjectType(GameObject go)
    {
        BaseController bc = go.GetComponent<BaseController>();
        if (bc == null)
            return Define.WorldObject.Unknown;

        return bc.WorldObjectType;
    }

    public void Despawn(GameObject go)
    {
        Define.WorldObject type = GetWorldObjectType(go);

        switch(type)
        {
            case Define.WorldObject.Monster:
                {
                    if(monsters.Contains(go))
                    {
                        monsters.Remove(go);
                        if (OnSpawnEvent != null)
                            OnSpawnEvent.Invoke(-1);
                    }
                    monsters.Remove(go);
                }
                break;
            case Define.WorldObject.Player:
                {
                    if (player == go)
                        player = null;
                }
                break;
        }

        Managers.Resource.Destroy(go);
    }
}
