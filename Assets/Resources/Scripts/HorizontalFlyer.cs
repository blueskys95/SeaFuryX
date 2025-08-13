using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HorizontalFlyer : MonoBehaviour
{
    public Vector3 direction = Vector3.right;
    public float speed = 5f;
    void Update()
    {
        transform.position += direction.normalized * speed * Time.deltaTime;

        if (Mathf.Abs(transform.position.x) > 20f)
            Destroy(gameObject);
    }
}
