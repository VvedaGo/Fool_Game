using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FoolGame
{
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup), typeof(Image))]
    public sealed class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        private readonly Color _face = new Color32(250, 245, 232, 255);
        private readonly Color _back = new Color32(42, 79, 116, 255);
        private readonly Color _playable = new Color32(231, 255, 213, 255);
        private Deck _controller;
        private RectTransform _rect;
        private Image _background;
        private Image _suit;
        private Text _rank;
        private CanvasGroup _canvasGroup;
        private bool _inPlayerHand;
        private bool _dragging;
        private int _pointerId;
        private Vector3 _dragOffset;

        public CardValue Value { get; private set; }
        public RectTransform Rect => _rect;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _background = GetComponent<Image>();
            _canvasGroup = GetComponent<CanvasGroup>();
            _suit = transform.Find("Suit").GetComponent<Image>();
            _rank = GetComponentInChildren<Text>(true);
        }

        public void Bind(Deck controller, CardValue value, Sprite suit)
        {
            _controller = controller;
            Value = value;
            _suit.sprite = suit;
            _rank.text = value.Rank == 11 ? "J" : value.Rank == 12 ? "Q" :
                value.Rank == 13 ? "K" : value.Rank == 14 ? "A" : value.Rank.ToString();
        }

        public void Show(bool faceUp, bool inPlayerHand, bool playable)
        {
            gameObject.SetActive(true);
            _inPlayerHand = inPlayerHand;
            _suit.enabled = faceUp;
            _rank.enabled = faceUp;
            _background.color = faceUp ? (playable ? _playable : _face) : _back;
            _canvasGroup.blocksRaycasts = inPlayerHand && !_dragging;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_inPlayerHand && !_dragging && eventData.button == PointerEventData.InputButton.Left)
                _controller.TryPlay(this);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!_inPlayerHand || _dragging || eventData.button != PointerEventData.InputButton.Left ||
                !_controller.CanPlay(this) || !_controller.TryStartDrag(this))
                return;

            RectTransform canvas = _controller.DragLayer;
            if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(canvas, eventData.position,
                eventData.pressEventCamera, out Vector3 point))
            {
                _controller.EndDrag(this);
                return;
            }

            _dragging = true;
            _pointerId = eventData.pointerId;
            _dragOffset = _rect.position - point;
            _rect.SetParent(canvas, true);
            _rect.SetAsLastSibling();
            _canvasGroup.blocksRaycasts = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_dragging && eventData.pointerId == _pointerId &&
                RectTransformUtility.ScreenPointToWorldPointInRectangle(_controller.DragLayer, eventData.position,
                    eventData.pressEventCamera, out Vector3 point))
                _rect.position = point + _dragOffset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_dragging || eventData.pointerId != _pointerId)
                return;

            _dragging = false;
            _controller.EndDrag(this);
            if (!_controller.IsOverTable(eventData) || !_controller.TryPlay(this))
                _controller.Refresh();
        }

        private void OnDisable()
        {
            if (!_dragging)
                return;

            _dragging = false;
            if (_controller != null)
                _controller.EndDrag(this);
        }
    }
}
