using DG.Tweening;
using Hanafuda.Entity;
using R3;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Hanafuda.Card
{
    public enum CardPosition
    {
        山札,
        場,
        プレイヤー,
        相手,
        スコア,
        相手スコア
    }
}

    namespace Hanafuda.Card
{
    public class CardView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Sprite _backImage;
        [SerializeField] private GameObject _getableIcon;
        [SerializeField] private float _turnSpeed;
        [SerializeField] private Ease _firstEase;
        [SerializeField] private Ease _secondEase;

        private SpriteRenderer _image;
        private bool _interactable = false;
        private ReactiveProperty<bool> _isFront = new();
        private CardInfomation _cardInfomation;
        private Subject<CardInfomation> _cardSubject = new();
        private CardPosition _cardPosition = CardPosition.山札;

        public static UnityAction ClickCardAction;
        public Observable<CardInfomation> CardRX => _cardSubject;

        public CardPosition CardPosition => _cardPosition;

        public Sequence Turn()
        {
            var sq = DOTween.Sequence();
            AudioManager.Instance.SE.Play("Card_Turn");

            return sq.Append(transform.DORotate(new Vector3(0, -90, 0), _turnSpeed).SetEase(_firstEase))
                .AppendCallback(() => { _isFront.Value = !_isFront.Value; })
                .Join(transform.DORotate(Vector3.zero, _turnSpeed).SetEase(_secondEase));
        }

        public void SetCard(CardInfomation info)
        {
            _cardInfomation = info;

            _image = GetComponent<SpriteRenderer>();
            _image.sortingOrder = 0;
            _isFront.Subscribe(isFront =>
            {
                _image.sprite = isFront ? _cardInfomation?.Image : _backImage;
            });
        }

        public void SetFront(bool isFront)
        {
            _isFront.Value = isFront;
        }

        public void SetInteractable(bool interactable)
        {
            _interactable = interactable;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_interactable) return;

            ClickCardAction?.Invoke();
            _cardSubject.OnNext(_cardInfomation);
        }

        public void ChangeOrderInLayer(int layerValue)
        {
            _image.sortingOrder = layerValue;
        }

        public void ChangSortingLayer(string name)
        {
            _image.sortingLayerName = name;
        }


        public void ChangePosition(CardPosition position)
        {
            _cardPosition = position;
        }

        public void SetGetableIcon(bool getable)
        {
            _getableIcon.SetActive(getable);
        }

        public void ColorChange(Color color)
        {
            _image.color = color;
        }
    }
}