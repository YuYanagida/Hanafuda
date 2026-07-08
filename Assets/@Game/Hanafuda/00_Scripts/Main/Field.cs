using Cysharp.Threading.Tasks;
using Hanafuda.Card;
using Hanafuda.Entity;
using ObservableCollections;
using System.Collections.Generic;
using VContainer;

namespace Hanafuda.Main
{
    public class Field
    {
        private CardModel _cardModel;
        private ObjectManager _objectManager;
        private ObservableList<CardInfomation> _fieldCards = new(10);

        private const int FIELD_DRAW_NUMBER = 4;

        public IReadOnlyList<CardInfomation> FieldCards => _fieldCards;
        public ObservableList<CardInfomation> FieldCardsRX => _fieldCards;

        [Preserve, Inject]
        public Field(CardModel cardModel, ObjectManager objectManager)
        {
            _cardModel = cardModel;
            _objectManager = objectManager;
        }

        public async UniTask SetField()
        {
            for (int i = 0; i < FIELD_DRAW_NUMBER; i++)
            {
                var card = _cardModel.DrawCard();
                _fieldCards.Add(card);
                if (i == FIELD_DRAW_NUMBER - 1)
                {
                    await _objectManager.SetCardPosition(card, CardPosition.ê);
                }
                else
                {
                    _objectManager.SetCardPosition(card, CardPosition.ê).Forget();
                }
            }
        }

        public void Add(CardInfomation card)
        {
            _fieldCards.Add(card);
        }

        public void Remove(CardInfomation card)
        {
            _fieldCards.Remove(card);
        }

        public void RemoveRange(IEnumerable<CardInfomation> removeRange)
        {
            foreach (var removeCard in removeRange)
            {
                _fieldCards.Remove(removeCard);
            }
        }
    }
}