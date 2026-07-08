using Hanafuda.Entity;
using System.Collections.Generic;
using UnityEngine;

namespace Hanafuda.Card
{
    [CreateAssetMenu(fileName = "CardInfoSO", menuName = "Scriptable Objects/Hanafuda/CardInfoSO")]
    public class CardInfoSO : ScriptableObject
    {
        [SerializeField] private List<CardInfomation> _cardInfo;

        public IReadOnlyList<CardInfomation> CardInfo => _cardInfo;
    }
}