using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    private Vector3 offset;     // 오프셋 생성
    [SerializeField] private float minZ = -2f;
    [SerializeField] private float maxZ = 2f;

    private void Start()
    {
        offset = transform.position - player.transform.position;     // 카메라와 플레이어 사이의 거리를 offset으로 설정
    }

    private void FixedUpdate()
    {
        Vector3 targetPosition = player.position + offset;

        // z축만 Clamp 처리해서 제한된 범위 내에서만 따라가게
        targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 5f);
    }

    public void SetTarget(Transform newTarget)
    {
        player = newTarget;
        offset = transform.position - player.transform.position; // 새로운 타겟에 대한 오프셋 재설정
    }
}
