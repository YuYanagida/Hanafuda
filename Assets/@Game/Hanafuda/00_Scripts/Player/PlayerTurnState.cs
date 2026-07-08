using Cysharp.Threading.Tasks;
using Hanafuda.Card;
using Hanafuda.Entity;
using R3;
using System;
using System.Collections.Generic;
using VContainer;
using ZLinq;

namespace Hanafuda.Main.Player
{
    public class PlayerTurnState : TurnStateBase, ITurnState
    {

        private List<CardInfomation> _getableCards = new(8);

        [Preserve, Inject]
        public PlayerTurnState(ObjectManager objectManager, UIManager uIManager, Field field, CardModel cardModel, HandCategory handCategory, YakuAnimationManager yakuAnimationManager) : base(objectManager, uIManager, field, cardModel, handCategory, yakuAnimationManager)
        {
            _objectManager = objectManager;
            _uiManager = uIManager;
            _field = field;
            _cardModel = cardModel;
            _handCategory = handCategory;
            _yakuAnimationManager = yakuAnimationManager;
        }

        public override TurnStateType TurnStateType => TurnStateType.PlayerTurn;

        protected override TurnStateType _opponentStateType => TurnStateType.NPCTurn;

        protected override CardPosition _playerPosition => CardPosition.プレイヤー;

        public void Init()
        {
            _token = _cancellationTokenSource.Token;

            SubscribeGetPoint();

            _uiManager.IsKoikoiRX.SubscribeAwait(async (isKoikoi, ct) =>
            {
                await CheckResult(isKoikoi);

            }, AwaitOperation.Sequential).RegisterTo(_token);
        }

        protected override void AfterGetPoint()
        {
            _uiManager.UIPannel.SetActive(true);
        }

        protected override void ChooseFromTwoCards(IReadOnlyList<CardInfomation> fieldCards)
        {
            _objectManager.SetInteractable(fieldCards, true);
            //場の選択カードを強調
            for (int i = 0; i < fieldCards.Count; i++)
            {
                _objectManager.GetableCard(fieldCards[i], true);
            }

            _objectManager.CardRX.Where(selectCard => fieldCards.AsValueEnumerable().Contains(selectCard)).Take(1).Subscribe(selectCard =>
            {
                for (int i = 0; i < fieldCards.Count; i++)
                {
                    _objectManager.GetableCard(fieldCards[i], false);
                }

                _selectCard = selectCard;
            });
        }

        public void OnStateBegin()
        {
            _uiManager.ChangeCurrentTurnText("あなたのターンです");

            //手札0枚でターンを迎えた場合自動終了（両者の手札が無くなった）
            if (_handCards.Count == 0)
            {
                _winSubject.OnNext((0, TurnStateType));
                return;
            }

            _objectManager.SetInteractable(_handCards, true);
            _objectManager.CardRX.Take(1).SubscribeAwait(async (card, ct) =>
            {
                //補助アイコン非表示
                for (int i = 0; i < _getableCards.Count; i++)
                {
                    _objectManager.GetableCard(_getableCards[i], false);
                }

                //対応する季節のカードが2枚以上ある場合は選ぶ
                //0-1枚の時は自動で進行する

                await UniTask.Yield();
                await UseHand(card);
                //計算の中でReactivePropertyに代入する
                CalculationHandScore();

                await UniTask.WaitUntil(() => _transitionable, cancellationToken: ct);

                _nextStateSubject.OnNext(_opponentStateType);

            }, AwaitOperation.Sequential).RegisterTo(_token);

            _getableCards.Clear();
            //場と比べて重ねられる札を強調
            foreach (var card in _handCards)
            {
                var getableFieldCards = _field.FieldCards.AsValueEnumerable().Where(fieldCard => fieldCard.Month == card.Month).ToArray();
                if (getableFieldCards.Length == 0)
                    continue;

                _getableCards.Add(card);
                foreach (var fieldCard in getableFieldCards)
                {
                    _getableCards.Add(fieldCard);
                }

                for (int i = 0; i < _getableCards.Count; i++)
                {
                    _objectManager.GetableCard(_getableCards[i], true);
                }
            }
        }

        public void OnStateEnd()
        {
            _objectManager.SetInteractable(_scoreCards, false);
            _objectManager.SetInteractable(_field.FieldCards, false);
            _objectManager.SetInteractable(_handCards, false);
        }

        public void Update()
        {

        }
    }
}