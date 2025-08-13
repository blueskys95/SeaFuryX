using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_PlayerScore : UI_Scene
{
    enum GameObjects
    {
        PlayerScore
    }

    PlayerStat _playerStat;
    TextMeshProUGUI _scoreText;

    public override void Init()
    {
        Bind<GameObject>(typeof(GameObjects));
        _playerStat = Managers.Game.GetPlayer().GetComponent<PlayerStat>();

        _scoreText = Get<GameObject>((int)GameObjects.PlayerScore).GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        GameObject player = Managers.Game.GetPlayer();
        if (player == null) return;

        PlayerStat playerStat = player.GetComponent<PlayerStat>();
        if (playerStat == null) return;

        _scoreText.text = "Score : " + _playerStat.Score.ToString(); 
    }
}
