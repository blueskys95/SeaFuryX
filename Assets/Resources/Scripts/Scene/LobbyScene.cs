using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LobbyScene : BaseScene
{
    FadeEffect _fadeEffect;
    protected override void Init()
    {
        base.Init();

        SceneType = Define.Scene.LobbyScene;

        _fadeEffect = GameObject.Find("FadeImage").GetComponent<FadeEffect>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            StartCoroutine(GoToGameScene());
        }
    }

    IEnumerator GoToGameScene()
    {
        yield return StartCoroutine(_fadeEffect.Fade(0,1));
        Managers.Scene.LoadScene(Define.Scene.EvoShooter);
    }

    public override void Clear()
    {
        Debug.Log("LobbyScene Clear!");
    }
}
