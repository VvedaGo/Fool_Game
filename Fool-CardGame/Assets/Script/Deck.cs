using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FoolGame
{
    public sealed class Deck : MonoBehaviour
    {
        private const float ThinkTime = 0.55f;
        private const float HudWidth = 1300f;
        private const float HudHeight = 48f;
        private const float HudY = 258f;
        private const int HudFontSize = 28;

        [SerializeField] private GameObject _cardPrefab;
        [SerializeField] private Sprite[] _suitImage;
        [SerializeField] private RectTransform[] _handPoint;
        [SerializeField] private GameObject _table;
        [SerializeField] private GameObject _beat;
        [SerializeField] private GameObject _startButton;
        [SerializeField] private RectTransform _canvas;
        [SerializeField] private RectTransform _trump;
        [SerializeField] private Button _passButton;
        [SerializeField] private Button _takeButton;
        [SerializeField] private Button _restartButton;

        private readonly BotStrategy _strategy = new BotStrategy();
        private Match _match;
        private RoundView _view;
        private Table _dropZone;
        private Text _status;
        private Coroutine _botTurn;
        private Card _dragged;
        private bool _ready;

        public RectTransform DragLayer => _canvas;

        private void Awake()
        {
            _ready = _cardPrefab != null && _cardPrefab.GetComponent<Card>() != null &&
                _suitImage != null && _suitImage.Length == Match.SuitCount && _handPoint != null &&
                _handPoint.Length == 2 && _handPoint[0] != null && _handPoint[1] != null &&
                _table != null && _beat != null && _trump != null && _canvas != null &&
                _startButton != null && _passButton != null && _takeButton != null && _restartButton != null;

            if (!_ready || !_table.TryGetComponent(out _dropZone) ||
                !_table.TryGetComponent(out RectTransform table) || !_beat.TryGetComponent(out RectTransform beat))
            {
                _ready = false;
                Debug.LogError("FoolGame scene bindings are incomplete.", this);
                return;
            }

            _status = CreateStatus();
            _view = new RoundView(this, _cardPrefab, _suitImage, _handPoint, table, beat, _trump);
            Refresh();
        }

        private void OnDisable()
        {
            if (_botTurn != null)
                StopCoroutine(_botTurn);
            _botTurn = null;
            _dragged = null;
        }

        private void OnEnable()
        {
            if (_ready)
                Advance();
        }

        public void PullCard()
        {
            if (!_ready || _dragged != null)
                return;

            if (_botTurn != null)
                StopCoroutine(_botTurn);
            _botTurn = null;
            _match = new Match(new System.Random());
            _startButton.SetActive(false);
            Advance();
        }

        public bool CanPlay(Card card)
        {
            return _match != null && _match.CanPlay(Match.Player, card.Value);
        }

        public bool TryStartDrag(Card card)
        {
            if (_dragged != null)
                return false;

            _dragged = card;
            _passButton.interactable = false;
            _takeButton.interactable = false;
            return true;
        }

        public void EndDrag(Card card)
        {
            if (_dragged == card)
                _dragged = null;
        }

        public bool TryPlay(Card card)
        {
            if (_dragged != null || _match == null || !_match.Play(Match.Player, card.Value))
                return false;

            Advance();
            return true;
        }

        public bool IsOverTable(PointerEventData pointer) => _dropZone.Contains(pointer);

        public void Beat()
        {
            if (_dragged == null && _match != null && _match.Pass(Match.Player))
                Advance();
        }

        public void Take()
        {
            if (_dragged == null && _match != null && _match.Take(Match.Player))
                Advance();
        }

        public void Refresh()
        {
            if (!_ready)
                return;

            if (_match != null)
                _view.Render(_match);
            _restartButton.interactable = _match != null;
            _passButton.interactable = _dragged == null && _match != null &&
                _match.State == RoundState.FinishAttack && _match.ActiveSeat == Match.Player;
            _takeButton.interactable = _dragged == null && _match != null &&
                _match.State == RoundState.Defend && _match.ActiveSeat == Match.Player;
            _status.text = DescribeMatch();
        }

        private void Advance()
        {
            Refresh();
            if (_botTurn == null && _match != null && _match.State != RoundState.Finished &&
                _match.ActiveSeat == Match.Opponent && isActiveAndEnabled)
                _botTurn = StartCoroutine(PlayBotTurn());
        }

        private IEnumerator PlayBotTurn()
        {
            Match active = _match;
            yield return new WaitForSecondsRealtime(ThinkTime);

            _botTurn = null;
            if (active != _match || active.State == RoundState.Finished || active.ActiveSeat != Match.Opponent)
                yield break;

            CardValue? card = _strategy.Choose(active, Match.Opponent);
            if (card.HasValue)
                active.Play(Match.Opponent, card.Value);
            else if (active.State == RoundState.Defend)
                active.Take(Match.Opponent);
            else
                active.Pass(Match.Opponent);

            Advance();
        }

        private string DescribeMatch()
        {
            if (_match == null)
                return "Fool • Press Start";
            if (_match.State == RoundState.Finished)
                return (_match.Winner == Match.Player ? "You win!" :
                    _match.Winner == Match.Opponent ? "You are the fool." : "Draw.") + "  •  Restart to play again";

            string action;
            if (_match.ActiveSeat == Match.Opponent)
                action = "Opponent is playing";
            else if (_match.State == RoundState.Defend)
                action = "Cover the attack or press Take";
            else if (_match.State == RoundState.FinishAttack)
                action = "Add a matching rank or press Pass";
            else
                action = "Tap a card or drag it onto the table";

            return action + "  •  Stock: " + _match.StockCount + "  •  Opponent: " + _match.Hand(Match.Opponent).Count;
        }

        private Text CreateStatus()
        {
            var hud = new GameObject("Round status", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            var rect = (RectTransform)hud.transform;
            rect.SetParent(_canvas, false);
            rect.anchoredPosition = new Vector2(0, HudY);
            rect.sizeDelta = new Vector2(HudWidth, HudHeight);
            var text = hud.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = HudFontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color32(18, 30, 45, 255);
            text.raycastTarget = false;
            return text;
        }
    }
}
