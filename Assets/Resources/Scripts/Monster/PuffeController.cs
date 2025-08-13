using Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuffeController : MonsterController
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float fireInterval = 2f;        // 버스트 간 간격
    [SerializeField] float burstDelay = 0.15f;        // 연속 발사 간 딜레이
    [SerializeField] int burstCount = 3;             // 몇 발 쏠지

    private bool isFire = false;


    protected override void UpdateMoving()
    {
        base.UpdateMoving();

        if (IsReadyToFire && !isFire)
            StartCoroutine(FireBurstRoutine());
    }

    IEnumerator FireBurstRoutine()
    {
        isFire = true;

        for (int i = 0; i < burstCount; i++)
        {
            FirePuffeBullet();
            yield return new WaitForSeconds(burstDelay);
        }

        yield return new WaitForSeconds(fireInterval);
        isFire = false;
    }

    private void FirePuffeBullet()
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
