using Cysharp.Threading.Tasks;
using DG.Tweening;
using Hanafuda.Card;
using Hanafuda.Entity;
using Hanafuda.Main.Player;
using R3;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using ZLinq;

namespace Hanafuda.Main
{
    [System.Serializable]
    public struct ScoreTypeTransforms
    {
        [SerializeField] private Transform[] _scoreTrans;

        public readonly Transform[] ScoreTrans => _scoreTrans;
        public readonly Transform GokoTrans { get { return _scoreTrans[0]; } }
        public readonly Transform TaneTrans { get { return _scoreTrans[1]; } }
        public readonly Transform TanTrans { get { return _scoreTrans[2]; } }
        public readonly Transform KasuTrans { get { return _scoreTrans[3]; } }


    }
}
namespace Hanafuda.Main
{
    public class ObjectManager : MonoBehaviour
    {
        [SerializeField] private CardView _cardPrefab;
        [SerializeField] private Transform _deckPosition;
        [SerializeField] private Transform _fieldTrans;
        [SerializeField] private Transform _playerHandTrans;
        [SerializeField] private Transform _npcHandTrans;
        [SerializeField] private float _playerHandDuration;
        [SerializeField] private ScoreTypeTransforms _playerScoreTypeTrans;
        [SerializeField] private ScoreTypeTransforms _npcScoreTypeTrans;

        private ObjectLayout _layout;
        private SortingGroup[] _sortingGroups;

        private Dictionary<CardInfomation, CardView> _cardObjcets = new(40);
        private Subject<CardInfomation> _cardSubject = new();
        private Subject<bool> _isKoikoiSubject = new();

        private readonly string DEFAULT = "Default";
        private readonly string MOVING = "Moving";
        private readonly string TOP = "Top";
        private readonly string MOVE_SE = "Card_Move";
        private readonly string PUT_SE = "Card_Put";
        private readonly string GET_SE = "Card_Get";

        public R3.Observable<CardInfomation> CardRX => _cardSubject;

        private void Awake()
        {
            _layout = new(_playerHandDuration);
            _sortingGroups = _fieldTrans.parent.GetComponentsInChildren<SortingGroup>();
        }

        /// <summary> 山札のカードをめくる </summary>
        public async UniTask SetFieldCard(CardInfomation info)
        {
            var card = SetCardObject(info, _fieldTrans, false);
            card.transform.position = _deckPosition.position;
            await card.Turn();

            card.ChangePosition(CardPosition.場);
        }

        /// <summary> カードを取札に移動 </summary>
        public async UniTask SetScoreCard(CardInfomation info, CardInfomation fieldCardInfo, TurnStateType stateType)
        {
            var transforms = stateType == TurnStateType.PlayerTurn ? _playerScoreTypeTrans : _npcScoreTypeTrans;
            var position = stateType == TurnStateType.PlayerTurn ? CardPosition.スコア : CardPosition.相手スコア;
            var parent = ScoreTypeTrans(info, transforms);
            var fieldCardParent = ScoreTypeTrans(fieldCardInfo, transforms);

            //場のカードを下にしたいので先に設定
            var fieldCard = SetCardObject(fieldCardInfo, fieldCardParent, true);
            var card = SetCardObject(info, parent, true);

            fieldCard.ChangSortingLayer(MOVING);
            card.ChangSortingLayer(TOP);

            fieldCard.ChangeOrderInLayer(_layout.NextLayer[fieldCardParent]);
            _layout.AddNextLayer(fieldCardParent);

            card.ChangeOrderInLayer(_layout.NextLayer[parent]);
            _layout.AddNextLayer(parent);

            await DOTween.Sequence()
                .Append(card.transform.DOMove(fieldCard.transform.position, .5f))
                .Join(DOVirtual.DelayedCall(.3f, () => AudioManager.Instance.SE.Play(GET_SE), false))
                .Append(card.transform.DOMove(_layout.NextPosDict[parent], .5f))
                .Join(fieldCard.transform.DOMove(_layout.NextPosDict[fieldCardParent], .5f))
                .ToUniTask(cancellationToken: destroyCancellationToken);

            AudioManager.Instance.SE.Play(PUT_SE);
            card.ChangSortingLayer(DEFAULT);
            fieldCard.ChangSortingLayer(DEFAULT);

            await SetLayout();
            card.ChangePosition(position);
            fieldCard.ChangePosition(position);
        }

        public async UniTask SetScoreCard(CardInfomation info, IReadOnlyList<CardInfomation> fieldCardInfos, TurnStateType stateType)
        {
            var transforms = stateType == TurnStateType.PlayerTurn ? _playerScoreTypeTrans : _npcScoreTypeTrans;
            var position = stateType == TurnStateType.PlayerTurn ? CardPosition.スコア : CardPosition.相手スコア;
            var parent = ScoreTypeTrans(info, transforms);
            List<Transform> fieldCardParents = new();
            List<CardView> fieldCards = new();

            foreach (var fieldCardInfo in fieldCardInfos)
            {
                var fieldCardParent = ScoreTypeTrans(fieldCardInfo, transforms);
                fieldCardParents.Add(fieldCardParent);
                var fieldCard = SetCardObject(fieldCardInfo, fieldCardParent, true);
                fieldCards.Add(fieldCard);
                fieldCard.ChangSortingLayer(MOVING);
                fieldCard.ChangeOrderInLayer(_layout.NextLayer[fieldCardParent]);
                _layout.AddNextLayer(fieldCardParent);
            }

            var card = SetCardObject(info, parent, true);
            card.ChangSortingLayer(TOP);
            card.ChangeOrderInLayer(_layout.NextLayer[parent]);
            _layout.AddNextLayer(parent);

            await DOTween.Sequence()
                .Append(card.transform.DOMove(fieldCards[0].transform.position, .5f))
                .Join(DOVirtual.DelayedCall(.3f, () => AudioManager.Instance.SE.Play(GET_SE), false))
                .Append(card.transform.DOMove(_layout.NextPosDict[parent], .5f))
                .Join(fieldCards[0].transform.DOMove(_layout.NextPosDict[fieldCardParents[0]], .5f))
                .Append(fieldCards[1].transform.DOMove(_layout.NextPosDict[fieldCardParents[1]], .5f))
                .Append(fieldCards[2].transform.DOMove(_layout.NextPosDict[fieldCardParents[2]], .5f))
                .ToUniTask(cancellationToken: destroyCancellationToken);
            AudioManager.Instance.SE.Play(PUT_SE);

            card.ChangSortingLayer(DEFAULT);
            foreach (var fieldCard in fieldCards)
                fieldCard.ChangSortingLayer(DEFAULT);

            await SetLayout();
            card.ChangePosition(position);
            foreach (var fieldCard in fieldCards)
                fieldCard.ChangePosition(position);
        }

        private Transform ScoreTypeTrans(CardInfomation info, ScoreTypeTransforms transforms)
        {
            return info.Type switch
            {
                CardType.五光 => transforms.GokoTrans,
                CardType.タネ => transforms.TaneTrans,
                CardType.タン => transforms.TanTrans,
                CardType.カス => transforms.KasuTrans,
                CardType.菊に杯 => transforms.TaneTrans
            };
        }

        /// <summary> カードの移動 </summary>
        public async UniTask SetCardPosition(CardInfomation info, CardPosition position)
        {
            var parent = GetParentPosition(position);

            var card = SetCardObject(info, parent, position != CardPosition.相手);

            if (card.CardPosition != CardPosition.山札)
            {
                card.ChangSortingLayer(MOVING);
                await card.transform.DOMove(_layout.NextPos, 0.5f).ToUniTask(cancellationToken: destroyCancellationToken);
                card.ChangSortingLayer(DEFAULT);
                AudioManager.Instance.SE.Play(PUT_SE);
            }

            await SetLayout();
            card.ChangePosition(position);
        }

        public void EnableSortingGroup(bool enable)
        {
            foreach (var group in _sortingGroups)
            {
                group.enabled = enable;
            }
        }

        public void SetInteractable(IReadOnlyList<CardInfomation> targetCards, bool interactable)
        {
            foreach (var card in targetCards)
            {
                _cardObjcets[card].SetInteractable(interactable);
            }
        }

        public void GetableCard(CardInfomation info, bool getable)
        {
            _cardObjcets[info].SetGetableIcon(getable);
        }

        /// <summary> カードの生成または再利用 </summary>
        private CardView SetCardObject(CardInfomation info, Transform parent, bool isFront)
        {
            if (_cardObjcets.TryGetValue(info, out var card))
            {
                card.transform.parent = parent;
                card.SetFront(isFront);

                return card;
            }
            else
            {
                var obj = Instantiate(_cardPrefab, parent);
                obj.SetFront(isFront);
                obj.transform.position = _deckPosition.position;

                //初期設定
                obj.SetCard(info);
                obj.CardRX.Subscribe(card =>
                {
                    _cardSubject.OnNext(card);
                });
                _cardObjcets.Add(info, obj);

                return obj;
            }
        }

        /// <summary> CardPositionによって親を決定する </summary>
        private Transform GetParentPosition(CardPosition position)
        {
            return position switch
            {
                CardPosition.場 => _fieldTrans,
                CardPosition.プレイヤー => _playerHandTrans,
                CardPosition.相手 => _npcHandTrans,
                _ => throw new System.NotImplementedException()
            };
        }

        private async UniTask SetLayout()
        {
            await UniTask.WhenAll(
                _layout.SetLayout(_playerHandTrans),
                _layout.SetLayout(_npcHandTrans), _layout.GridLayout(_fieldTrans),
                _layout.StackLayout(_playerScoreTypeTrans.ScoreTrans),
                _layout.StackLayout(_npcScoreTypeTrans.ScoreTrans));
        }
    }
}