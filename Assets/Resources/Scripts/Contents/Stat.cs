using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class Stat : MonoBehaviour
{
    [SerializeField] protected int level;
    [SerializeField] protected int hp;
    [SerializeField] protected int maxHp;

    [SerializeField] protected int attack;
    [SerializeField] protected int defense;

    //[SerializeField] protected float moveSpeed;

    public int Level { get { return level; } set { level = value; } }
    public int Hp { get { return hp; } set { hp = value; } }
    public int MaxHp { get { return maxHp; } set { maxHp = value; } }
    public int Attack { get { return attack; } set { attack = value; } }
    public int Defense { get { return defense; } set { defense = value; } }
    //public float MoveSpeed { get { return moveSpeed; } set { moveSpeed = value; } }

    void Start()
    {
        //level = 1;
        //hp = 100;
        //maxHp = 100;
        //attack = 10;
        //defense = 5;
        //moveSpeed = 5.0f;
    }

    public virtual void OnDamaged(Stat attacker)
    {
        int damage = Mathf.Max(0, attacker.Attack - Defense);
        Hp -= damage;
        if (Hp <= 0)
        {
            Hp = 0;
            OnDead(attacker);
        }
    }
    protected virtual void OnDead(Stat attacker)
    {
        PlayerStat playerStat = attacker as PlayerStat;

        if(playerStat != null)
        {
            playerStat.Exp += 5;      
            playerStat.Score += 100;  
        }

        Managers.Game.Despawn(gameObject);

        float itemSpawnRate = 0.25f;
        if (Random.value <= itemSpawnRate)
        {
            string[] itemPaths = { "Item/Item_RecoverHP", "Item/Item_RecoverExp", "Item/Item_RecoverBP" };
            int randomIndex = Random.Range(0, itemPaths.Length);

            Managers.Game.Spawn(Define.WorldObject.Item, transform.position, itemPaths[randomIndex]);
        }


        Debug.Log("몬스터가 Despawn되었습니다. " + gameObject.name);
    }
}
