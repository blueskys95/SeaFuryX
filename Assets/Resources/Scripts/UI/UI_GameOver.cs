using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_GameOver : UI_Scene
{
    enum GameObjects
    {
        GameOverText,
        RestartText,
    }

    public override void Init()
    {
        Bind<GameObject>(typeof(GameObjects));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Managers.Scene.LoadScene(Define.Scene.LobbyScene);
            Debug.Log("¿Ã∞≈ ø÷ æ»µ≈?");
        }
    }
}
