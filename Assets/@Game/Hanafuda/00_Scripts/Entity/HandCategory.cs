using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using ZLinq;
namespace Hanafuda.Entity
{
    [Preserve]
    public class HandCategory
    {
        private List<CardInfomation> _GokoList = new(5);
        private List<CardInfomation> _TaneList = new(10);
        private List<CardInfomation> _TanList = new(10);
        private List<CardInfomation> _KasuList = new(20);
        private List<Yaku> _YakuList = new(5);
        private bool IsKikuNiSakazuki = false;

        public IReadOnlyList<Yaku> YakuList => _YakuList;

        public int CalculationScore(IReadOnlyCollection<CardInfomation> cardInfo)
        {
            ClearList();

            foreach (var card in cardInfo)
            {
                switch (card.Type)
                {
                    case CardType.五光: _GokoList.Add(card); break;
                    case CardType.タネ: _TaneList.Add(card); break;
                    case CardType.タン: _TanList.Add(card); break;
                    case CardType.カス: _KasuList.Add(card); break;
                    case CardType.菊に杯: IsKikuNiSakazuki = true; break;
                }
            }

            var score = Gokou() +
                        SakeDeIppai() +
                        Tane() +
                        Tan() +
                        Kasu();

            return score;
        }

        private void ClearList()
        {
            _GokoList.Clear();
            _TaneList.Clear();
            _TanList.Clear();
            _KasuList.Clear();
            _YakuList.Clear();
            IsKikuNiSakazuki = false;
        }

        private int Gokou()
        {
            //5枚揃った
            if (_GokoList.AsValueEnumerable().Count() > 4)
            {
                _YakuList.Add(Yaku.五光);
                return 10;
            }

            else
            {
                //雨入り
                if (_GokoList.AsValueEnumerable().Any(card => card.Month == Months.November))
                {
                    if (_GokoList.AsValueEnumerable().Count() > 3)
                    {
                        _YakuList.Add(Yaku.雨四光);
                        return 7;
                    }
                    else return 0;
                }

                //雨無し
                else
                {
                    (int score, Yaku yaku) = _GokoList.AsValueEnumerable().Count() switch
                    {
                        4 => (8, Yaku.四光),
                        3 => (5, Yaku.三光),
                        _ => (0, Yaku.役無し)
                    };

                    _YakuList.Add(yaku);
                    return score;
                }
            }
        }

        private int SakeDeIppai()
        {
            //菊に盃があるかどうか
            if (!IsKikuNiSakazuki) return 0;

            //花見もしくは月見の数
            int hand = 0;
            for (int i = 0; i < _GokoList.Count; i++)
            {
                if (_GokoList[i].Month == Months.March)
                {
                    _YakuList.Add(Yaku.花見で一杯);
                    hand++;
                }
                if (_GokoList[i].Month == Months.August)
                {
                    _YakuList.Add(Yaku.月見で一杯);
                    hand++;
                }
            }

            //花見・月見1つにつき5点
            return 5 * hand;
        }

        private int Tane()
        {
            int score = 0;
            score += IsKikuNiSakazuki ? 1 : 0;

            //タネの6月（蝶）7月（猪）10月（鹿）があるかどうか
            (bool Ino, bool Shika, bool Chou) = (false, false, false);

            for (int i = 0; i < _TaneList.Count; i++)
            {
                if (_TaneList[i].Month == Months.July)
                    Ino = true;
                if (_TaneList[i].Month == Months.October)
                    Shika = true;
                if (_TaneList[i].Month == Months.June)
                    Chou = true;
            }

            if (Ino && Shika && Chou)
            {
                // 3枚ともあれば5点、他のタネ1枚ごとに1点プラス
                _YakuList.Add(Yaku.猪鹿蝶);
                score += _TaneList.AsValueEnumerable().Count() + 2;
                return score;
            }
            else
            {
                //無ければタネ5枚以上1点、１枚増えるごとに加算
                score += _TaneList.AsValueEnumerable().Count() - 4;
                if (score > 0)
                {
                    _YakuList.Add(Yaku.タネ);
                }
                return Mathf.Max(score, 0);
            }
        }

        private int Tan()
        {
            int Akatan = 0;
            int Aotan = 0;
            int Tan = 0;

            for (int i = 0; i < _TanList.Count; i++)
            {
                switch (_TanList[i].Month)
                {
                    case Months.January or Months.February or Months.March: Akatan++; break;
                    case Months.June or Months.September or Months.October: Aotan++; break;
                    default: Tan++; break;
                }
            }

            var total = Akatan + Aotan + Tan;

            //赤短青短なら10点 + 他のタン
            if (Akatan + Aotan == 6)
            {
                _YakuList.Add(Yaku.赤短青短);
                return 10 + Tan;
            }

            //赤短 or 青短でも5点 + 他のタン
            if (Akatan == 3)
            {
                _YakuList.Add(Yaku.赤短);
                return total + 2;
            }
            if (Aotan == 3)
            {
                _YakuList.Add(Yaku.青短);
                return total + 2;
            }

            //それ以外は5枚で1点、１枚増えるごとに加算
            if (total - 4 > 0)
            {
                _YakuList.Add(Yaku.タン);
            }
            return Mathf.Max(total - 4, 0);
        }

        private int Kasu()
        {
            int score = 0;
            //菊に盃はカスとしても扱う
            score += IsKikuNiSakazuki ? 1 : 0;
            score += _KasuList.AsValueEnumerable().Count() - 9;

            //カス10枚で1点、1枚増えるごとに加算
            if (score > 0)
            {
                _YakuList.Add(Yaku.カス);
            }
            return Mathf.Max(score, 0);
        }
    }
}