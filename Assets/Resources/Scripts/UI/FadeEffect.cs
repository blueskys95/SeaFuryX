using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class FadeEffect : MonoBehaviour
{
    [SerializeField]
    [Range(0.01f, 10f)]         // 마우스 드래그 가능한 Slider UI 생성
    private float fadeTime;
    private Image image;

    private void Awake()
    {
        DontDestroyOnLoad(transform.root.gameObject);
        image = GetComponent<Image>();
    }

    private void Update()
    {
      
    }

    public IEnumerator Fade(float start, float end)
    {
        float currentTime = 0.0f;
        float percent = 0.0f;

        while(percent < 1)
        {
            currentTime += Time.deltaTime;
            percent = currentTime / fadeTime;

            Color color = image.color;
            color.a = Mathf.Lerp(start, end, percent);
            image.color = color;

            yield return null;
        }
    }
}


