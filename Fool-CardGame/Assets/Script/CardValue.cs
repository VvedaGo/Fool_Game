namespace FoolGame
{
    public readonly struct CardValue
    {
        public CardValue(int suit, int rank)
        {
            Suit = suit;
            Rank = rank;
        }

        public int Suit { get; }
        public int Rank { get; }
        public int Id => (Suit * (Match.MaxRank - Match.MinRank + 1)) + Rank - Match.MinRank;

        public bool Beats(CardValue attack, int trump)
        {
            return Suit == attack.Suit ? Rank > attack.Rank : Suit == trump;
        }
    }
}
