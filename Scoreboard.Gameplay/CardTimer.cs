using System.Collections.Generic;

namespace Scoreboard.Gameplay
{
    public static class CardTimer
    {
        public static void Tick(IList<Card> cards)
        {
            for (int i = cards.Count - 1; i >= 0; i--)
            {
                Card card = cards[i];
                if (card.Time > 0)
                {
                    card.Time--;
                }
                else
                {
                    cards.RemoveAt(i);
                }
            }
        }
    }
}
