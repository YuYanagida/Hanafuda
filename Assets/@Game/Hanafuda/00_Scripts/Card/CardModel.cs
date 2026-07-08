using Hanafuda.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using VContainer;

namespace Hanafuda.Card
{
    [Preserve]
    public class CardModel
    {
        private IReadOnlyList<CardInfomation> cardDataBase;
        private LinkedList<CardInfomation> _deck = new();

        public void Init(CardInfoSO so)
        {
            cardDataBase = so.CardInfo;
        }

        public void SetDeck()
        {
            var shaffleList = cardDataBase.OrderBy(a => Guid.NewGuid());

            foreach (var card in shaffleList)
            {
                _deck.AddLast(card);
            }
        }

        public CardInfomation DrawCard()
        {
            var drawCard = _deck.First;
            _deck.RemoveFirst();
            return drawCard.Value;
        }
    }
}