using System.Collections;
using System.Collections.Generic;
using System.Transactions;
using UnityEngine;

public class GuidedBullet : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] float rotateSpeed = 200f;
    [SerializeField] float lifeTime = 3f;

    Transform target;
    float timer;

    [SerializeField] GameObject hitPrefab;

    public Stat GuidedBulletMonsterStat { get; set; }

    private void Start()
    {
        target = GameObject.FindWithTag("Player")?.transform;
        timer = 0f;
    }
    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        timer += Time.deltaTime;
        if (timer > lifeTime)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 dir = (target.position - transform.position).normalized;
        Quaternion toRotation = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotateSpeed*Time.deltaTime);

        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerStat targetStat = other.GetComponent<PlayerStat>();
            if (targetStat != null && GuidedBulletMonsterStat != null)
            {
                targetStat.OnDamaged(GuidedBulletMonsterStat); // Apply damage to the monster
                Debug.Log("조개탄 데미지를 받았습니다.");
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
