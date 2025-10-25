using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets._Scripts.Views.Transition
{
    public class ButtonScalable : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public Vector3 scaleDown;
        public Vector3 scaleNormal;

        public void OnPointerDown(PointerEventData eventData)
        {
            transform.DOScale(scaleDown, 0.1f).SetUpdate(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            transform.DOScale(scaleNormal, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }
}
