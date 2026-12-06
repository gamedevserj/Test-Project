using DG.Tweening;
using UnityEngine;

public class TweenTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.DOScale(new Vector3(5, 5, 5), 1)
            .SetDelay(1)
            .SetEase(Ease.InElastic)
            .OnComplete(() => { Debug.Log("complete!"); });

    }

}
