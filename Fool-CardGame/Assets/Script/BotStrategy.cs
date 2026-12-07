namespace FoolGame
{
    public sealed class BotStrategy
    {
        public CardValue? Choose(Match match, int seat)
        {
            CardValue? choice = null;
            int bestCost = int.MaxValue;
            foreach (CardValue card in match.Hand(seat))
            {
                if (!match.CanPlay(seat, card))
                    continue;

                int cost = card.Rank + (card.Suit == match.TrumpCard.Suit ? Match.MaxRank : 0);
                if (cost >= bestCost)
                    continue;

                choice = card;
                bestCost = cost;
            }

            return choice;
        }
    }
}
