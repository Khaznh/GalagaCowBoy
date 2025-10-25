using DG.Tweening;
using UnityEngine;

public class MoveTransition : MonoBehaviour
{
    [SerializeField] private Vector3 startPos;
    [SerializeField] private Vector3 endPos;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        Move();
    }

    private void Move()
    {
        rectTransform.localPosition = startPos;
        rectTransform.DOLocalMove(endPos, 1f).SetEase(Ease.Linear).SetUpdate(true);
    }
}
