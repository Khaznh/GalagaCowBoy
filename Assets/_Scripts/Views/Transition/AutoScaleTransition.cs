using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._Scripts.Views.Transition
{
    public class AutoScaleTransition : MonoBehaviour
    {
        public Vector3 startScale;
        public Vector3 endScale;
        public float duration = 0.3f;

        private void OnEnable()
        {
            transform.localScale = startScale;
            transform.DOScale(endScale, duration).SetEase(Ease.OutBack).OnComplete(() =>
            {
            }).SetUpdate(true);
        }
    }
}
