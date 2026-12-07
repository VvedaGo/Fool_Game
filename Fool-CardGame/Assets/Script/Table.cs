using UnityEngine;
using UnityEngine.EventSystems;

namespace FoolGame
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class Table : MonoBehaviour
    {
        public bool Contains(PointerEventData eventData)
        {
            return RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform,
                eventData.position, eventData.pressEventCamera);
        }
    }
}
