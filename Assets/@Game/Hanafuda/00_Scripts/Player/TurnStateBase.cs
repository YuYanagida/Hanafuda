using Cysharp.Threading.Tasks;
using Hanafuda.Card;
using Hanafuda.Entity;
using R3;
using System;
using System.Collections.Generic;
using System.Threading;
using VContainer;
using ZLinq;

namespace Hanafuda.Main.Player
{
    public abstract class TurnStateBase : IDisposable
    {
        protected ObjectManager _objectManager;
        protected UIManager _uiManager;
        protected Field _field;
        protected CardModel _cardModel;
        protected HandCategory _handCategory;
        protected YakuAnimationManager _yakuAnimationManager;

        protected Subject<TurnStateType> _nextStateSubject = new();
        protected Subject<(int, TurnStateType)> _winSubject = new();
        protected Subject<Unit> _koikoiSubject = new();
        protected ReactiveProperty<int> _score = new();
        protected List<CardInfomation> _handCards = new(HAND_DRAW_NUMBER);
        protected List<CardInfomation> _scoreCards = new(20);
        protected CancellationTokenSource _cancellationTokenSource = new();
        protected CancellationToken _token;

        protected bool isKoikoi = false;
        protected bool _transitionable = true;
        protected CardInfomation _selectCard = null;

        protected const int HAND_DRAW_NUMBER = 4;

        public abstract TurnStateType TurnStateType { get; }
        protected abstract TurnStateType _opponentStateType { get; }
        protected abstract CardPosition _playerPosition { get; }

        public Observable<TurnStateType> NextStateRX => _nextStateSubject;
        public Observable<(int score, TurnStateType playerType)> WinRX => _winSubject;
        public Observable<Unit> KoikoiRX => _koikoiSubject;

        public TurnStateBase(ObjectManager objectManager, UIManager uIManager, Field field, CardModel cardModel, HandCategory handCategory, YakuAnimationManager yakuAnimationManager)
        {

        }

        public async UniTask SetHand()
        {
            for (int i = 0; i < HAND_DRAW_NUMBER; i++)
            {
                var card = _cardModel.DrawCard();
                _handCards.Add(card);

                if (i == HAND_DRAW_NUMBER - 1)
                {
                    await _objectManager.SetCardPosition(card, _playerPosition);
                }
                else
                {
                    _objectManager.SetCardPosition(card, _playerPosition).Forget();
                }
            }
        }

        protected abstract void AfterGetPoint();

        protected abstract void ChooseFromTwoCards(IReadOnlyList<CardInfomation> fieldCards);

        protected void SubscribeGetPoint()
        {
            _score.Skip(1).SubscribeAwait(async (value, ct) =>
            {
                _transitionable = false;

                //相手がこいこいしている場合は得点を2倍にする
                if (isKoikoi)
                    value *= 2;

                foreach (var yaku in _handCategory.YakuList)
                {
                    await _yakuAnimationManager.YakuEvent(yaku);
                }

                //手札が0枚なら強制終了
                if (_handCards.Count == 0 && value > 0)
                {
                    _winSubject.OnNext((value, TurnStateType));
                    _cancellationTokenSource.Cancel();
                    return;
                }

                AfterGetPoint();

            }, AwaitOperation.Drop);
        }

        protected async UniTask CheckResult(bool isKoikoi)
        {
            _uiManager.UIPannel.SetActive(false);

            if (isKoikoi)
            {
                //こいこいしたことをEntryPointに送る
                _koikoiSubject.OnNext(Unit.Default);

                //こいこいアニメーション
                await _yakuAnimationManager.KoikoiAnimation();
            }
            else
            {
                //スコアと勝者であることをEntryPointに送る
                //相手がこいこいしているなら得点2倍
                var score = _score.Value;
                if (isKoikoi)
                    score *= 2;

                _winSubject.OnNext((score, TurnStateType));
                _cancellationTokenSource.Cancel();
            }

            _transitionable = true;
        }

        public void OtherPlayerIsKoikoi()
        {
            isKoikoi = true;
        }

        protected async UniTask UseHand(CardInfomation handCard)
        {
            //手札から場に出す
            var handCards = SameFieldCards(handCard);
            await UseCard(handCard, handCards);

            //山札をめくる
            var drawCard = _cardModel.DrawCard();
            await _objectManager.SetFieldCard(drawCard);

            //めくったカードを場に出す
            var drawCards = SameFieldCards(drawCard);
            await UseCard(drawCard, drawCards);
        }

        /// <summary> 選択カードの月が場に何枚あるか </summary>
        private List<CardInfomation> SameFieldCards(CardInfomation selectCard)
        {
            var selectCards = _field.FieldCards.AsValueEnumerable().Where(card => card.Month == selectCard.Month).ToList();
            return selectCards;
        }

        /// <summary> 選択した月のカードが0枚なら場に加え、１枚ならそれぞれ取得札にし、２枚ならどちらか片方を取得札にし、３枚なら全てを取得札にする </summary>
        private async UniTask UseCard(CardInfomation useCard, IReadOnlyList<CardInfomation> fieldCards)
        {
            int count = fieldCards.Count;
            _handCards.Remove(useCard);
            switch (count)
            {
                case 0:
                    _field.Add(useCard);
                    await _objectManager.SetCardPosition(useCard, CardPosition.場);
                    break;

                case 1:
                    var getCard = fieldCards.AsValueEnumerable().First();
                    _field.Remove(getCard);

                    //重なりは場のカードが下になるので、登録も場のカードが先
                    _scoreCards.Add(getCard);
                    _scoreCards.Add(useCard);

                    await _objectManager.SetScoreCard(useCard, getCard, TurnStateType);
                    break;

                case 2:

                    ChooseFromTwoCards(fieldCards);

                    await UniTask.WaitUntil(() => _selectCard != null);

                    _field.Remove(_selectCard);
                    _scoreCards.Add(useCard);
                    _scoreCards.Add(_selectCard);

                    await _objectManager.SetScoreCard(useCard, _selectCard, TurnStateType);
                    _selectCard = null;

                    break;

                case 3:
                    _field.RemoveRange(fieldCards);

                    _scoreCards.Add(useCard);

                    await _objectManager.SetScoreCard(useCard, fieldCards, TurnStateType);
                    break;
            }
        }

        protected void CalculationHandScore()
        {
            var score = _handCategory.CalculationScore(_scoreCards);

            //7点以上なら2倍にする
            if (score >= 7)
                score *= 2;

            _score.Value = score;
        }

        public void Dispose()
        {
            _cancellationTokenSource.Cancel();
        }
    }
}