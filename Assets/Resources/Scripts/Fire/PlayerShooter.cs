using System.Collections;
using System.Collections.Generic;
using System.Resources;
using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public GameObject Bullet;
    public Transform FirePos;

    private Stat _stat;

    private void Start()
    {
        _stat = GetComponent<Stat>();
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            GameObject go = Instantiate(Bullet, FirePos.position, FirePos.transform.rotation);
            PlayerBullet bullet = go.GetComponent<PlayerBullet>();
            if(bullet != null)
                bullet._attackerStat = _stat;
        }

    }
}
