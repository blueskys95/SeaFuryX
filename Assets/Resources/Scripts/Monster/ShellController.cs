using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShellController : MonsterController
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
            FireShellBullets();
        }
    }

    private void FireShellBullets()
    {
        Vector3 forward = -transform.forward;

        FireBulletInDirection(forward);
    }

    private void FireBulletInDirection(Vector3 direction)
    {
        GameObject go = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        GuidedBullet bullet = go.GetComponent<GuidedBullet>();
        go.transform.rotation = Quaternion.LookRotation(direction);
        if (bullet != null)
        {
            bullet.GuidedBulletMonsterStat = _stat;
        }
    }
}
