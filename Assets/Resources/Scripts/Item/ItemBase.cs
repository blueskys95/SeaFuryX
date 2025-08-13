using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBase : MonoBehaviour
{
    public Define.WorldObject WorldObjectType { get; protected set; } = Define.WorldObject.Unknown;

    [SerializeField] private float rotateSpeed; 
    private void Awake()
    {
        WorldObjectType = Define.WorldObject.Item;
        Destroy(gameObject, 10f);
    }

    private void Update()
    {
        transform.Rotate(new Vector3(0, rotateSpeed * Time.deltaTime, 0), Space.World);
    }
}
