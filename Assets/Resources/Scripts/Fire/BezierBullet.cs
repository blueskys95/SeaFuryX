using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BezierBullet : MonoBehaviour
{
    public Vector3 startPoint;
    public Vector3 controlPoint;
    public Vector3 endPoint;
    public float duration = 1.0f;
    private float timer = 0f;

    [SerializeField] GameObject hitPrefab;
    public Stat _bezierBulletMonsterStat { get; set; }

    public void SetDirection(Vector3 dir)
    {
        startPoint = transform.position;
        controlPoint = startPoint + Vector3.up * 2f + dir * 2f;
        endPoint = startPoint + dir * 5f;
    }
    void Update()
    {
        timer += Time.deltaTime / duration;
        if(timer>1f)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 a = Vector3.Lerp(startPoint, controlPoint, timer);
        Vector3 b = Vector3.Lerp(controlPoint, endPoint, timer);
        transform.position = Vector3.Lerp(a, b, timer);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerStat targetStat = other.GetComponent<PlayerStat>();
            if (targetStat != null && _bezierBulletMonsterStat != null)
            {
                targetStat.OnDamaged(_bezierBulletMonsterStat); // Apply damage to the monster
                Debug.Log("오징어탄 데미지를 받았습니다.");
            }

            if (hitPrefab != null)
            {
                Vector3 hitPos = other.ClosestPoint(transform.position);
                Quaternion hitRot = Quaternion.LookRotation(-transform.forward);

                GameObject hitVFX = Instantiate(hitPrefab, hitPos, hitRot);
                Destroy(hitVFX, 1.0f);
            }

            Destroy(gameObject); // Destroy the bullet on collision
        }
    }
}
