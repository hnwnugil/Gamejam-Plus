using UnityEngine;
using UnityEngine.EventSystems;

namespace WarungMadura.UI
{
    /// <summary>
    /// Kartu yang bisa diseret dengan mouse. Posisi tidak memengaruhi logika game.
    /// Butuh Graphic dengan Raycast Target di objek ini. Asumsi: parent tanpa rotasi/skala.
    /// </summary>
    public class DraggableCard : MonoBehaviour, IBeginDragHandler, IDragHandler
    {
        private RectTransform _rect, _parent;
        private Canvas _canvas;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _parent = (RectTransform)transform.parent;
            _canvas = GetComponentInParent<Canvas>().rootCanvas;
        }

        public void OnBeginDrag(PointerEventData e) => transform.SetAsLastSibling();

        public void OnDrag(PointerEventData e)
        {
            Vector2 pos = (Vector2)_rect.localPosition + e.delta / _canvas.scaleFactor;

            // Jepit ke dalam parent supaya kartu tidak hilang keluar layar.
            Rect bounds = _parent.rect;
            Vector2 size = _rect.rect.size, pivot = _rect.pivot;
            pos.x = Mathf.Clamp(pos.x, bounds.xMin + size.x * pivot.x, bounds.xMax - size.x * (1f - pivot.x));
            pos.y = Mathf.Clamp(pos.y, bounds.yMin + size.y * pivot.y, bounds.yMax - size.y * (1f - pivot.y));
            _rect.localPosition = pos;
        }
    }
}
