using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseController : MonoBehaviour
{
    [SerializeField] protected Vector3 destPos;

    [SerializeField] Define.State state = Define.State.Moving;

    protected GameObject lockTarget;

    public Define.WorldObject WorldObjectType { get; protected set; } = Define.WorldObject.Unknown;        
    
    public virtual Define.State State
    {
        get { return state; }
        set
        {
            state = value;

            Animator anim = GetComponent<Animator>();
            switch(state)
            {
                case Define.State.Die:
                    break;
                case Define.State.Moving:
                    break;
                case Define.State.Skill:
                    break;
            }
        }
    }
    private void Start()
    {
        Init();
    }
    void Update()
    {
        switch(State)
        {
            case Define.State.Die:
                UpdateDie();
                break;
            case Define.State.Moving:
                UpdateMoving();
                break;
            case Define.State.Skill:
                UpdateSkill();
                break;
        }
    }

    public abstract void Init();
    protected virtual void UpdateDie() { }
    protected virtual void UpdateMoving() { }
    protected virtual void UpdateSkill() { }
}
