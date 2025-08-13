using System.Collections;
using System.Collections.Generic;
using TMPro;
using TreeEditor;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.AI;

public class MonsterController : BaseController
{
    protected Stat _stat;

    [SerializeField] float scanRange = 10.0f;
    [SerializeField] float attackRange = 2.0f;

    private Vector3 moveDir;
    private float moveSpeed = 2f;

    private float lastDirectionChangeTime = 0f;
    [SerializeField] private float directionChangeInterval = 2f;

    private bool isCollision = false;
    private float reflectDistance;

    private bool isReadyToFire = false;
    protected bool IsReadyToFire => isReadyToFire;


    public override void Init()
    {
        WorldObjectType = Define.WorldObject.Monster;
        _stat = gameObject.GetComponent<Stat>();

        State = Define.State.Moving;
        reflectDistance = 0.05f;

        if (gameObject.GetComponentInChildren<UI_HPBar>() == null)
            Managers.UI.MakeWorldSpaceUI<UI_HPBar>(transform);          // UI 출력
    }

    protected override void UpdateMoving()
    {
        GameObject player = Managers.Game.GetPlayer();
        if(player != null)
        {
            float dist = Vector3.Distance(player.transform.position, transform.position);
            if(dist <= scanRange)
            {
                lockTarget = player;
            }
        }

        if (Time.time - lastDirectionChangeTime > directionChangeInterval)     // 이 조건을 걸지 않으면 오브젝트가 떨린다.
        {
            SetRandomDirection();
            lastDirectionChangeTime = Time.time;
        }

        transform.rotation = Quaternion.Euler(0f, -90f, 0f);            // 몬스터가 플레이어를 바라보도록 설정
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    protected override void UpdateSkill()
    {
        
    }

    void SetRandomDirection()
    {
        if (isCollision)
            return;
        float angle = Random.Range(0f, 360f);
        Vector3 dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        moveDir = dir.normalized;
    }

    void OnHitEvent()
    {
        Stat targetStat = lockTarget.GetComponent<Stat>();         // 상대방의 Stat
        targetStat.OnDamaged(_stat);
    }

    IEnumerator ResetCollisionFlag()
    {
        yield return new WaitForSeconds(0.1f);
        isCollision = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle") && !isCollision)
        {
            isCollision = true;

            // 반사 방향 + 위치 보정
            moveDir = -moveDir;
            transform.position += moveDir * reflectDistance;
            lastDirectionChangeTime = Time.time;

            StartCoroutine(ResetCollisionFlag());
        }
        else if(other.CompareTag("MonsterFireZone"))
        {
            isReadyToFire = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            isCollision = false;
        }
        else if(other.CompareTag("MonsterFireZone"))
        {
            isReadyToFire = false;
        }
    }
}

