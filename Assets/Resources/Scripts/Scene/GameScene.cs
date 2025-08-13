using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameScene : BaseScene
{
    Coroutine co;

    FadeEffect _fadeEffect;

    private void Start()
    {
        _fadeEffect = GameObject.Find("FadeImage").GetComponent<FadeEffect>();
        _fadeEffect.StartCoroutine(_fadeEffect.Fade(1, 0));
    }
    protected override void Init()
    {
        base.Init();

        SceneType = Define.Scene.Game;

        Dictionary<int, Data.Stat> dict = Managers.Data.StatDict;

        GameObject player = Managers.Game.Spawn(Define.WorldObject.Player, transform.position, "Player/EvoPlayer");

        CameraController cameraController = Camera.main.gameObject.GetOrAddComponent<CameraController>();
        cameraController.SetTarget(player.transform);

        TileController tileController = GameObject.FindObjectOfType<TileController>();
        if (tileController != null)
            tileController.SetPlayerTransform(player.transform);
    }

    public override void Clear()
    {

    }
}
