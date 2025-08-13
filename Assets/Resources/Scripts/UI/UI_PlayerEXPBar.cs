using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_PlayerEXPBar : UI_Scene
{
    enum GameObjects
    {
        PlayerEXPBar
    }

    PlayerStat _playerStat;

    public override void Init()
    {
        Bind<GameObject>(typeof(GameObjects));
        _playerStat = Managers.Game.GetPlayer().GetComponent<PlayerStat>();
    }

    private void Update()
    {
        float ratio = _playerStat.Exp / (float)_playerStat.MaxExp;
        SetExpRatio(ratio);
    }

    public void SetExpRatio(float ratio)
    {
        GetObject((int)GameObjects.PlayerEXPBar).GetComponent<Slider>().value = ratio;
    }
}
