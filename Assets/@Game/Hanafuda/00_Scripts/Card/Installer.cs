using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Hanafuda.Card
{
    public class Installer
    {
        private CardInfoSO _cardInfoSO;
        private CardRepository _cardRepository = new();

        private CardModel _cardModel;

        [Preserve, Inject]
        public Installer(CardModel cardModel, CardInfoSO cardInfoSO)
        {
            _cardModel = cardModel;
            _cardInfoSO = cardInfoSO;
        }

        public async UniTask Init()
        {
            Debug.Log("ロード開始");
            //await _cardRepository.LoadSO();
            Debug.Log("ロード完了");

            //_cardInfoSO = _cardRepository.CardInfoSO;
            _cardModel.Init(_cardInfoSO);
            _cardModel.SetDeck();
        }
    }
}