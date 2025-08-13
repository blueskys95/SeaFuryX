using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    Vector3 direction;
    [SerializeField] private float bulletSpeed;
    [SerializeField] GameObject hitPrefab;
    public Stat _attackerStat { get; set; }

    private void Start()
    {
        transform.Rotate(0f, 180f, 0f);
        Destroy(gameObject, 1.2f); 
    }

    void Update()
    {
        transform.Translate(Vector3.forward * bulletSpeed * 5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Monster"))
        {
            Stat targetStat = other.GetComponent<Stat>();
            if (targetStat != null && _attackerStat != null)
            {
                targetStat.OnDamaged(_attackerStat);
            }

            if (hitPrefab != null)
            {
                Vector3 hitPos = other.ClosestPoint(transform.position);
                Quaternion hitRot = Quaternion.LookRotation(-transform.forward);

                GameObject hitVFX = Instantiate(hitPrefab, hitPos, hitRot);
                Destroy(hitVFX, 1.0f); 
            }

            Destroy(gameObject); 
        }
    }
}
