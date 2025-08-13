using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KrakeController : MonsterController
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
            FireKrakeBullets();
        }
    }

    private void FireKrakeBullets()
    {
        Vector3[] directions =
            {

        Quaternion.AngleAxis(-54f, Vector3.up) * transform.forward,
        Quaternion.AngleAxis(-18f, Vector3.up) * transform.forward,
        Quaternion.AngleAxis(18f, Vector3.up) * transform.forward,
        Quaternion.AngleAxis(54f, Vector3.up) * transform.forward,
        };

        foreach (var dir in directions)
        {
            GameObject go = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            var bullet = go.GetComponent<BezierBullet>();
            bullet.SetDirection(dir);  // 방향만 넘겨주면
            if (bullet != null)
            {
                bullet._bezierBulletMonsterStat = _stat;
            }
        }
    }
}
