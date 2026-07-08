using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Hanafuda.Card
{
    public class CardRepository
    {
        private readonly string SO_NAME = "CardInfoSO";

        public CardInfoSO CardInfoSO { get; private set; }

        public async UniTask LoadSO()
        {
            var so = await Addressables.LoadAssetAsync<CardInfoSO>(SO_NAME).Task;
            CardInfoSO = so;
        }
    }
}