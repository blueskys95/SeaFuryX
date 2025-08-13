using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerController : BaseController
{
    PlayerStat _playerStat;
    UI_PlayerBPBar _playerBPBar;


    public override void Init()
    {
        if (Managers.Game.EvolutionState == Define.EvolutionState.Shark)
            transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        WorldObjectType = Define.WorldObject.Player;
        _playerStat = gameObject.GetComponent<PlayerStat>();
        _playerBPBar = transform.GetComponent<UI_PlayerBPBar>();

        if (gameObject.GetComponentInChildren<UI_PlayerScore>() == null)
            Managers.UI.ShowSceneUI<UI_PlayerScore>();
        if (gameObject.GetComponentInChildren<UI_PlayerHPBar>() == null)
            Managers.UI.ShowSceneUI<UI_PlayerHPBar>();        

        if (gameObject.GetComponentInChildren<UI_PlayerEXPBar>() == null)
            Managers.UI.ShowSceneUI<UI_PlayerEXPBar>();        

        if (gameObject.GetComponentInChildren<UI_PlayerBPBar>() == null)
            Managers.UI.ShowSceneUI<UI_PlayerBPBar>();
    }
    private void Update()
    {
        RecoverBp(Time.deltaTime);         
    }
    private void Start()
    {
        Init();
        Managers.Input.SetTarget(transform);
    }

    private void RecoverBp(float deltaTime)
    {
        if (_playerStat.Bp >= _playerStat.MaxBp)
            return;
        _playerStat.Bp += deltaTime * _playerStat.BoostChargeRate;
    }   
}
