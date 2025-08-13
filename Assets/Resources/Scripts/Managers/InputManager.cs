using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputManager
{
    public Action KeyAction = null;
    //private float speed;
    //private float scrollingSpeed;

    Transform _target;      
    Rigidbody _rb;
    PlayerStat _playerStat;
    PlayerSkinController _playerSkinController;
    Vector3 pendingMove = Vector3.zero;

    private bool isBoosting = false;
    public void Init()
    {
        //this.speed = speed;
        //this.scrollingSpeed = scrollingSpeed;
        //this.boostSpeed = boostSpeed;
    }

    public void SetTarget(Transform playerTarget)
    {
        _target = playerTarget;
        _rb = _target.GetComponent<Rigidbody>();
        _playerStat = _target.GetComponent<PlayerStat>();
        _playerSkinController = _target.GetComponent<PlayerSkinController>();
    }

    public void OnUpdate()
    {
        if (Input.anyKey && KeyAction != null)
            return;

        if (_target == null || _rb == null || _playerStat == null) return;

        pendingMove = Vector3.right * _playerStat.MoveSpeed;

        if (Input.GetKeyDown(KeyCode.Z) && _playerStat.Bp > 0f)
        {
            isBoosting = true;
        }
        if (Input.GetKeyUp(KeyCode.Z))
        {
            isBoosting = false;
        }
        if (isBoosting)
        {
            if (_playerStat.Bp <= 0f)
            {
                isBoosting = false;
            }
            else
            {
                pendingMove += Vector3.right * _playerStat.BoostSpeed;
                _playerStat.Bp -= Time.deltaTime * _playerStat.BoostConsumeRate;
            }
        }

        if (Input.GetKey(KeyCode.UpArrow))
            pendingMove += new Vector3(0.0f, 0.0f, 1.0f) * _playerStat.ControllSpeed;
        else if (Input.GetKey(KeyCode.DownArrow))
            pendingMove += new Vector3(0.0f, 0.0f, -1.0f) * _playerStat.ControllSpeed;

        if (Input.GetKey(KeyCode.E))
        {
            if (Managers.Game.EvolutionState == Define.EvolutionState.Shark)
                return;
            //EvolveToShark();
            _playerSkinController.EvolveToShark();
        }
    }

    public void OnFixedUpdate()
    {
        if (_rb == null) return;

        _rb.MovePosition(_rb.position + pendingMove * Time.fixedDeltaTime);
    }

    public void Clear()
    {
        KeyAction = null;
    }
}
