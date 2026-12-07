using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace FoolGame
{
    public sealed class MatchTests
    {
        [Test]
        public void DealLeavesUniqueHandsAndKeepsTrumpAtBottom()
        {
            var match = new Match(new Random(12));
            var ids = new HashSet<int>();
            for (int seat = 0; seat < 2; seat++)
            {
                Assert.AreEqual(Match.HandSize, match.Hand(seat).Count);
                foreach (CardValue card in match.Hand(seat))
                    Assert.IsTrue(ids.Add(card.Id));
            }

            Assert.IsTrue(ids.Add(match.TrumpCard.Id));
            Assert.AreEqual(24, match.StockCount);
        }

        [Test]
        public void TrumpBeatsOtherSuitsButNotAHigherTrump()
        {
            Assert.IsTrue(new CardValue(1, 6).Beats(new CardValue(2, 14), 1));
            Assert.IsFalse(new CardValue(1, 6).Beats(new CardValue(1, 7), 1));
            Assert.IsFalse(new CardValue(2, 14).Beats(new CardValue(1, 6), 1));
            Assert.IsFalse(new CardValue(2, 14).Beats(new CardValue(3, 6), 1));
            Assert.IsTrue(new CardValue(2, 7).Beats(new CardValue(2, 6), 1));
        }

        [Test]
        public void TakeKeepsTheAttackerAndTransfersUncoveredCards()
        {
            var match = new Match(new Random(10));
            int attacker = match.Attacker;
            int defender = match.Defender;
            CardValue lead = match.Hand(attacker)[0];
            Assert.IsFalse(match.Pass(attacker));
            Assert.IsFalse(match.Play(defender, match.Hand(defender)[0]));
            Assert.IsTrue(match.Play(attacker, lead));
            Assert.IsTrue(match.Take(defender));
            Assert.IsTrue(match.Pass(attacker));
            Assert.AreEqual(attacker, match.Attacker);
            Assert.AreEqual(7, match.Hand(defender).Count);
            Assert.IsTrue(System.Linq.Enumerable.Any(match.Hand(defender), card => card.Id == lead.Id));
        }

        [Test]
        public void SuccessfulDefenseSwitchesRolesAndRefills()
        {
            var strategy = new BotStrategy();
            for (int seed = 0; seed < 100; seed++)
            {
                var match = new Match(new Random(seed));
                int attacker = match.Attacker;
                int defender = match.Defender;
                match.Play(attacker, match.Hand(attacker)[0]);
                CardValue? defense = strategy.Choose(match, defender);
                if (!defense.HasValue)
                    continue;

                Assert.IsTrue(match.Play(defender, defense.Value));
                Assert.IsTrue(match.Pass(attacker));
                Assert.AreEqual(defender, match.Attacker);
                Assert.AreEqual(6, match.Hand(attacker).Count);
                Assert.AreEqual(6, match.Hand(defender).Count);
                Assert.AreEqual(22, match.StockCount);
                return;
            }

            Assert.Fail("No seed produced a legal defense.");
        }

        [Test]
        public void AutomatedMatchExhaustsStockAndFinishes()
        {
            var match = new Match(new Random(8));
            var strategy = new BotStrategy();
            var sawTrump = false;
            int moves = 0;
            for (; moves < 500 && match.State != RoundState.Finished; moves++)
            {
                for (int hand = 0; hand < 2; hand++)
                    sawTrump |= System.Linq.Enumerable.Any(match.Hand(hand), item => item.Id == match.TrumpCard.Id);
                int seat = match.ActiveSeat;
                CardValue? card = strategy.Choose(match, seat);
                Assert.IsTrue(card.HasValue ? match.Play(seat, card.Value) :
                    match.State == RoundState.Defend ? match.Take(seat) : match.Pass(seat));
            }

            Assert.Less(moves, 500);
            Assert.IsTrue(sawTrump);
            Assert.AreEqual(0, match.StockCount);
            Assert.AreEqual(RoundState.Finished, match.State);
            Assert.IsFalse(match.Pass(match.Winner));
        }
    }
}
