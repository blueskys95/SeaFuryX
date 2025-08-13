using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;

public class StarfishController : MonsterController
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float fireInterval = 2f;
    private float lastFireTime = 1f;

    protected override void UpdateMoving()
    {
        base.UpdateMoving();

        if (IsReadyToFire && Time.time - lastFireTime > fireInterval)
        {
            lastFireTime = Time.time;
            FireStarfishBullets();
        }
    }

    private void FireStarfishBullets()
    {
        Vector3 forward = -transform.forward;
        Vector3 left = Quaternion.AngleAxis(-45f, Vector3.up) * forward;
        Vector3 right = Quaternion.AngleAxis(45f, Vector3.up) * forward;

        FireBulletInDirection(left);
        FireBulletInDirection(forward);
        FireBulletInDirection(right);
    }

    private void FireBulletInDirection(Vector3 direction)
    {
        GameObject go = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        NormalBullet bullet = go.GetComponent<NormalBullet>();
        bullet.transform.rotation = Quaternion.LookRotation(direction);
   
        if (bullet != null)
        {
            bullet._normalBulletMonsterStat = _stat;
        }
    }
}
