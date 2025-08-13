using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_PlayerBPBar : UI_Scene
{
    [SerializeField] float boostChargeSpeed;

    enum GameObjects
    {
        PlayerBPBar
    }

    PlayerStat _playerStat;

    public override void Init()
    {
        Bind<GameObject>(typeof(GameObjects));
        _playerStat = Managers.Game.GetPlayer().GetComponent<PlayerStat>();
    }

    private void Update()
    {
        float ratio = _playerStat.Bp / (float)_playerStat.MaxBp;
        SetExpRatio(ratio);
    }

    public void SetExpRatio(float ratio)
    {
        GetObject((int)GameObjects.PlayerBPBar).GetComponent<Slider>().value = ratio;
    }
}
