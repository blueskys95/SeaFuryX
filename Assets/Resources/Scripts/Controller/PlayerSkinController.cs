using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkinController : MonoBehaviour
{
    [SerializeField] private GameObject whaleSkin;
    [SerializeField] private GameObject sharkSkin;
    void Start()
    {
        whaleSkin.SetActive(true);
        sharkSkin.SetActive(false);
    }

    public void EvolveToShark()
    {            
        whaleSkin.SetActive(false);
        sharkSkin.SetActive(true);

        //GameObject.Find("EvoPlayer").transform.GetChild(1).gameObject.SetActive(true);

        Camera.main.GetComponent<CameraController>().SetTarget(sharkSkin.transform);

        TileController tileController = GameObject.FindObjectOfType<TileController>();
        if (tileController != null)
            tileController.SetPlayerTransform(sharkSkin.transform);

        Managers.Game.EvolutionState = Define.EvolutionState.Shark;
    }

}
