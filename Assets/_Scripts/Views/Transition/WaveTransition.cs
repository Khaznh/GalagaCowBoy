using DG.Tweening;
using UnityEngine;

public class WaveTransition : MonoBehaviour
{
    public Vector3 startScale;
    public Vector3 endScale;
    public float duration = 0.3f;

    private void OnEnable()
    {
        transform.localScale = startScale;
        transform.DOScale(endScale, duration).SetEase(Ease.OutBack).OnComplete(() =>
        { gameObject.SetActive(false);
        }).SetUpdate(true);
    }
}
