using System;
using System.Collections.Generic;

namespace FoolGame
{
    public sealed class Match
    {
        public const int Player = 0;
        public const int Opponent = 1;
        public const int Draw = -1;
        public const int HandSize = 6;
        public const int SuitCount = 4;
        public const int MinRank = 6;
        public const int MaxRank = 14;

        private readonly List<CardValue> _stock = new List<CardValue>();
        private readonly List<CardValue>[] _hands = { new List<CardValue>(), new List<CardValue>() };
        private readonly List<RoundPair> _pairs = new List<RoundPair>(HandSize);
        private int _attackLimit;
        private bool _forcedTake;

        public Match(Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            for (int suit = 0; suit < SuitCount; suit++)
                for (int rank = MinRank; rank <= MaxRank; rank++)
                    _stock.Add(new CardValue(suit, rank));

            for (int i = _stock.Count - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                CardValue temporary = _stock[i];
                _stock[i] = _stock[other];
                _stock[other] = temporary;
            }

            TrumpCard = _stock[0];
            for (int i = 0; i < HandSize; i++)
            {
                DrawCard(Player);
                DrawCard(Opponent);
            }

            BeginRound(LowestTrump(Player) <= LowestTrump(Opponent) ? Player : Opponent);
        }

        public RoundState State { get; private set; }
        public int Attacker { get; private set; }
        public int Defender => 1 - Attacker;
        public int ActiveSeat => State == RoundState.Defend ? Defender : Attacker;
        public int Winner { get; private set; }
        public int StockCount => _stock.Count;
        public CardValue TrumpCard { get; }
        public IReadOnlyList<RoundPair> Pairs => _pairs;
        public IReadOnlyList<CardValue> Hand(int seat) => _hands[seat];

        public bool CanPlay(int seat, CardValue card)
        {
            if (State == RoundState.Finished || seat != ActiveSeat || FindCard(seat, card) < 0)
                return false;

            if (State == RoundState.Defend)
                return card.Beats(_pairs[_pairs.Count - 1].Attack, TrumpCard.Suit);

            if (_pairs.Count >= _attackLimit)
                return false;

            if (_pairs.Count == 0)
                return true;

            foreach (RoundPair pair in _pairs)
            {
                if (card.Rank == pair.Attack.Rank || (pair.Defense.HasValue && card.Rank == pair.Defense.Value.Rank))
                    return true;
            }

            return false;
        }

        public bool Play(int seat, CardValue card)
        {
            if (!CanPlay(seat, card))
                return false;

            _hands[seat].RemoveAt(FindCard(seat, card));
            if (State == RoundState.Defend)
            {
                _pairs[_pairs.Count - 1].Defend(card);
                State = RoundState.FinishAttack;
            }
            else
            {
                _pairs.Add(new RoundPair(card));
                State = _forcedTake ? RoundState.FinishAttack : RoundState.Defend;
            }

            return true;
        }

        public bool Pass(int seat)
        {
            if (seat != Attacker || State != RoundState.FinishAttack)
                return false;

            int next = _forcedTake ? Attacker : Defender;
            if (_forcedTake)
            {
                foreach (RoundPair pair in _pairs)
                {
                    _hands[Defender].Add(pair.Attack);
                    if (pair.Defense.HasValue)
                        _hands[Defender].Add(pair.Defense.Value);
                }
            }

            _pairs.Clear();
            Refill(Attacker);
            Refill(Defender);
            if (_stock.Count == 0 && (_hands[Player].Count == 0 || _hands[Opponent].Count == 0))
            {
                State = RoundState.Finished;
                Winner = _hands[Player].Count == _hands[Opponent].Count ? Draw :
                    _hands[Player].Count == 0 ? Player : Opponent;
            }
            else
                BeginRound(next);

            return true;
        }

        public bool Take(int seat)
        {
            if (seat != Defender || State != RoundState.Defend)
                return false;

            _forcedTake = true;
            State = RoundState.FinishAttack;
            return true;
        }

        private void BeginRound(int attacker)
        {
            Attacker = attacker;
            _attackLimit = Math.Min(HandSize, _hands[Defender].Count);
            _forcedTake = false;
            State = RoundState.Attack;
        }

        private int FindCard(int seat, CardValue card)
        {
            return _hands[seat].FindIndex(value => value.Id == card.Id);
        }

        private int LowestTrump(int seat)
        {
            int rank = MaxRank + 1;
            foreach (CardValue card in _hands[seat])
                if (card.Suit == TrumpCard.Suit && card.Rank < rank)
                    rank = card.Rank;
            return rank;
        }

        private void Refill(int seat)
        {
            while (_hands[seat].Count < HandSize && _stock.Count > 0)
                DrawCard(seat);
        }

        private void DrawCard(int seat)
        {
            int next = _stock.Count - 1;
            _hands[seat].Add(_stock[next]);
            _stock.RemoveAt(next);
        }
    }
}
