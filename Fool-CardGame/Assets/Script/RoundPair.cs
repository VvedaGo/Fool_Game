namespace FoolGame
{
    public sealed class RoundPair
    {
        public RoundPair(CardValue attack)
        {
            Attack = attack;
        }

        public CardValue Attack { get; }
        public CardValue? Defense { get; private set; }

        internal void Defend(CardValue card)
        {
            Defense = card;
        }
    }
}
