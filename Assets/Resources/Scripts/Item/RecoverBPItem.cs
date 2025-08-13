using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecoverBPItem : ItemBase
{
    PlayerStat _playerStat;

    private void Start()
    {
        
        _playerStat = Managers.Game.GetPlayer().GetComponent<PlayerStat>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (_playerStat != null)
            {
                _playerStat.Bp += 10;
                Destroy(gameObject); // 아이템 획득 후 오브젝트 제거
            }
        }
    }
}
