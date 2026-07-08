using System;
using UnityEngine;

namespace Hanafuda.Entity
{
    [Serializable]
    public class CardInfomation
    {
        [SerializeField] private Sprite _image;
        [SerializeField] private Months _month;
        [SerializeField] private CardType _type;
        [SerializeField] private int _id;

        public Sprite Image => _image;
        public Months Month => _month;
        public CardType Type => _type;
        public int ID => _id;
    }
}