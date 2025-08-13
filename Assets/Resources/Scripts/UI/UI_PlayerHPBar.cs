using Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_PlayerHPBar : UI_Scene
{
    enum GameObjects
    {
        PlayerHPBar
    }

    PlayerStat _playerStat;

    public override void Init()
    {
        Bind<GameObject>(typeof(GameObjects));
        _playerStat = Managers.Game.GetPlayer().GetComponent<PlayerStat>();
    }

    private void Update()
    {
        GameObject player = Managers.Game.GetPlayer();


        if (player == null) return;

        PlayerStat playerStat = player.GetComponent<PlayerStat>();
        if (playerStat == null) return;

        float ratio = _playerStat.Hp / (float)_playerStat.MaxHp;
        SetHpRatio(ratio);
    }

    public void SetHpRatio(float ratio)
    {
        GetObject((int)GameObjects.PlayerHPBar).GetComponent<Slider>().value = ratio;
    }
}
