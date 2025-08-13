using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerStat : Stat
{ 
    [SerializeField] protected int exp;
    [SerializeField] protected int maxExp;
    [SerializeField] protected float bp;
    [SerializeField] protected int maxBp;
    [SerializeField] protected int score;
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected float controllSpeed;
    [SerializeField] protected float boostSpeed;
    [SerializeField] protected float boostChargeRate;
    [SerializeField] protected float boostConsumeRate;

    public int Exp
    {
        get { return exp; }
        set
        {
            exp = value;
            // 레벨업 체크

            int level = 1;
            while(true)
            {
                Data.Stat stat;
                if (Managers.Data.StatDict.TryGetValue(level + 1, out stat) == false)       // false가 나오면 더 이상 레벨업 불가
                    break;
                if (exp < stat.totalExp)
                    break;
                level++;
            }

            if(level != Level)          // 레벨의 변화가 있다면
            {
                Debug.Log("Level Up!");
                Level = level;
                //SetStat(Level);
            }
        }
    }

    public int MaxExp { get { return maxExp; } set { maxExp = value; } }

    public float Bp { get { return bp; } set { bp = value; } }
    public int MaxBp { get { return maxBp; } set { maxBp = value; } }

    public int Score { get { return score; } set { score = value; } }

    public float MoveSpeed { get { return moveSpeed; } set { moveSpeed = value; } }

    public float ControllSpeed { get { return controllSpeed; } set { controllSpeed = value; } }

    public float BoostSpeed { get { return boostSpeed; } set { boostSpeed = value; } }
    public float BoostChargeRate { get { return boostChargeRate; } set { boostChargeRate = value; } }
    public float BoostConsumeRate { get { return boostConsumeRate; } set { boostConsumeRate = value; } }
    private void Start()
    {
        //level = 1;
        //exp = 0;
        //defense = 5;
        //moveSpeed = 5.0f;
        //gold = 0;
  
        //SetStat(level);
    }

    //public void SetStat(int level)
    //{
    //    Dictionary<int, Data.Stat> dict = Managers.Data.StatDict;
    //    Data.Stat stat = dict[level];
    //    hp = stat.maxHp;
    //    maxHp = stat.maxHp;
    //    attack = stat.attack;
    //}

    protected override void OnDead(Stat attacker)
    {
        Debug.Log("Player Dead"); 

        moveSpeed = 0f;
        controllSpeed = 0f;
        boostSpeed = 0f;

        if (gameObject.GetComponentInChildren<UI_GameOver>() == null)
            Managers.UI.ShowSceneUI<UI_GameOver>();
    }
}
