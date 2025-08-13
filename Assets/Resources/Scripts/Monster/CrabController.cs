using Data;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class CrabController : MonsterController
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float fireInterval = 2f;
    private float lastFireTime = 1f;

    protected override void UpdateMoving()
    {
        base.UpdateMoving();     // 혹시 공통로직 있을 경우

        if(IsReadyToFire && Time.time - lastFireTime > fireInterval)
        {
            lastFireTime = Time.time;
            FireCrabBullet();
        } 
    }
    private void FireCrabBullet()
    {
        GameObject go = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        NormalBullet bullet = go.GetComponent<NormalBullet>();
        bullet.transform.rotation = Quaternion.LookRotation(-transform.forward);
        if (bullet != null)
        {
            bullet._normalBulletMonsterStat = _stat;
        }
    }

}
