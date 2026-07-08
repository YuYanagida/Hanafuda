using Cysharp.Threading.Tasks;
using Hanafuda.Card;
using Hanafuda.Entity;
using System.Collections.Generic;
using VContainer;
using ZLinq;

namespace Hanafuda.Main.Player
{
    public class NPCTurnState : TurnStateBase, ITurnState
    {
        [Preserve, Inject]
        public NPCTurnState(ObjectManager objectManager, UIManager uIManager, Field field, CardModel cardModel, HandCategory handCategory, YakuAnimationManager yakuAnimationManager) : base(objectManager, uIManager, field, cardModel, handCategory, yakuAnimationManager)
        {
            _objectManager = objectManager;
            _uiManager = uIManager;
            _field = field;
            _cardModel = cardModel;
            _handCategory = handCategory;
            _yakuAnimationManager = yakuAnimationManager;
        }

        public override TurnStateType TurnStateType => TurnStateType.NPCTurn;

        protected override TurnStateType _opponentStateType => TurnStateType.PlayerTurn;

        protected override CardPosition _playerPosition => CardPosition.相手;

        public void Init()
        {
            _token = _cancellationTokenSource.Token;

            SubscribeGetPoint();

        }
        protected override async void AfterGetPoint()
        {
            await CheckResult(false);
        }

        protected override void ChooseFromTwoCards(IReadOnlyList<CardInfomation> fieldCards)
        {
            _selectCard = fieldCards.AsValueEnumerable().OrderBy(card => card.Type).First();
        }

        public async void OnStateBegin()
        {
            _uiManager.ChangeCurrentTurnText("あいてのターンです");

            //手札0枚でターンを迎えた場合自動終了（両者の手札が無くなった）
            if (_handCards.Count == 0)
            {
                _winSubject.OnNext((0, TurnStateType));
                return;
            }

            var card = SubmitCardPower(_field.FieldCards);

            //対応する季節のカードが2枚以上ある場合は選ぶ
            //0-1枚の時は自動で進行する

            await UseHand(card);
            CalculationHandScore();

            await UniTask.WaitUntil(() => _transitionable);
            _nextStateSubject.OnNext(_opponentStateType);
        }

        public void Update() { }

        public void OnStateEnd()
        {

        }

        //場にある取得可能な最も強いカードを決め、それを取得できる手札のカードを返す
        private CardInfomation SubmitCardPower(IReadOnlyList<CardInfomation> cardlist)
        {
            var intersect = _field.FieldCards.AsValueEnumerable().Where(fieldCard => _handCards.AsValueEnumerable().Any(card => card.Month == fieldCard.Month));

            if (intersect.Count() == 0)
                return _handCards[0];
            if (intersect.Any(card => card.Type == CardType.菊に杯))
                return _handCards.AsValueEnumerable().First(card => card.Month == Months.September);
            var sort = intersect.OrderBy(card => card.Type).ToList();
            return _handCards.AsValueEnumerable().First(card => card.Month == sort[0].Month);
        }
    }
}