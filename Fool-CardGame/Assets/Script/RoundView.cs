using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FoolGame
{
    public sealed class RoundView
    {
        private const float CardSpacing = 205f;
        private const float TableCardScale = 0.65f;
        private const float BotCardScale = 0.70f;
        private const float TableCenter = -40f;
        private const float TableAttackY = -65f;
        private const float TableDefenseY = 70f;

        private readonly Deck _controller;
        private readonly Card _prefab;
        private readonly Sprite[] _suits;
        private readonly RectTransform[] _hands;
        private readonly RectTransform _table;
        private readonly RectTransform _beat;
        private readonly RectTransform _trump;
        private readonly Dictionary<int, Card> _cards = new Dictionary<int, Card>();
        private readonly HashSet<int> _visible = new HashSet<int>();

        public RoundView(Deck controller, GameObject prefab, Sprite[] suits, RectTransform[] hands,
            RectTransform table, RectTransform beat, RectTransform trump)
        {
            _controller = controller;
            _prefab = prefab.GetComponent<Card>();
            _suits = suits;
            _hands = hands;
            _table = table;
            _beat = beat;
            _trump = trump;

            DisableLayout(_table);
            DisableLayout(_beat);
            foreach (RectTransform hand in _hands)
                DisableLayout(hand);
        }

        public void Render(Match match)
        {
            _visible.Clear();
            for (int seat = Match.Player; seat <= Match.Opponent; seat++)
            {
                IReadOnlyList<CardValue> hand = match.Hand(seat);
                bool player = seat == Match.Player;
                float spacing = Mathf.Min(CardSpacing, Mathf.Max(350f, _hands[seat].rect.width - CardSpacing)
                    / Mathf.Max(1, hand.Count - 1));

                for (int i = 0; i < hand.Count; i++)
                {
                    bool playable = player && match.CanPlay(seat, hand[i]);
                    Draw(hand[i], _hands[seat], new Vector2((i - ((hand.Count - 1) * 0.5f)) * spacing, 0),
                        player ? 1f : BotCardScale, player, player, playable);
                }
            }

            for (int i = 0; i < match.Pairs.Count; i++)
            {
                RoundPair pair = match.Pairs[i];
                float x = TableCenter + ((i - 2.5f) * CardSpacing);
                Draw(pair.Attack, _table, new Vector2(x, TableAttackY), TableCardScale, true, false, false);
                if (pair.Defense.HasValue)
                    Draw(pair.Defense.Value, _beat, new Vector2(x - 56f, TableDefenseY - 95f), TableCardScale, true, false, false);
            }

            if (match.StockCount > 0)
                Draw(match.TrumpCard, _trump, Vector2.zero, 0.8f, true, false, false);

            foreach (KeyValuePair<int, Card> entry in _cards)
                if (!_visible.Contains(entry.Key))
                    entry.Value.gameObject.SetActive(false);
        }

        private void Draw(CardValue value, RectTransform zone, Vector2 position, float scale, bool faceUp,
            bool playerHand, bool playable)
        {
            if (!_cards.TryGetValue(value.Id, out Card card))
            {
                card = Object.Instantiate(_prefab, zone, false);
                card.Bind(_controller, value, _suits[value.Suit]);
                _cards.Add(value.Id, card);
            }

            card.Rect.SetParent(zone, false);
            card.Rect.SetAsLastSibling();
            card.Rect.anchoredPosition3D = position;
            card.Rect.localScale = Vector3.one * scale;
            card.Show(faceUp, playerHand, playable);
            _visible.Add(value.Id);
        }

        private void DisableLayout(RectTransform zone)
        {
            LayoutGroup layout = zone.GetComponent<LayoutGroup>();
            if (layout != null)
                layout.enabled = false;
        }
    }
}
