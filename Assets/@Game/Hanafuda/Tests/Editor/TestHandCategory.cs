using Hanafuda.Card;
using Hanafuda.Entity;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;

public class TestHandCategory
{
    private CardRepository _cardRepository = new();
    private Dictionary<int, CardInfomation> _cardDict = new(48);

    private HandCategory _handCategory = new();

    [SetUp]
    public async Task Init()
    {
        await _cardRepository.LoadSO();

        var list = _cardRepository.CardInfoSO.CardInfo;
        foreach (var info in list)
        {
            if (_cardDict.ContainsKey(info.ID))
                continue;
            _cardDict.Add(info.ID, info);
        }
    }

    [Test]
    //20点札の役の確認
    public void Gokou()
    {
        //五光
        List<CardInfomation> goko = new() { _cardDict[101], _cardDict[301], _cardDict[801], _cardDict[1101], _cardDict[1201] };
        //四光
        List<CardInfomation> shiko = new() { _cardDict[101], _cardDict[301], _cardDict[801], _cardDict[1201] };
        //雨四光
        List<CardInfomation> ameshiko = new() { _cardDict[101], _cardDict[301], _cardDict[801], _cardDict[1101] };
        //三光
        List<CardInfomation> sanko = new() { _cardDict[101], _cardDict[301], _cardDict[801] };
        //小野道風に蛙を含む３枚
        List<CardInfomation> amesanko = new() { _cardDict[101], _cardDict[1101], _cardDict[1201] };

        Assert.AreEqual(10, _handCategory.CalculationScore(goko));
        Assert.AreEqual(8, _handCategory.CalculationScore(shiko));
        Assert.AreEqual(7, _handCategory.CalculationScore(ameshiko));
        Assert.AreEqual(5, _handCategory.CalculationScore(sanko));
        Assert.AreEqual(0, _handCategory.CalculationScore(amesanko));
    }

    [Test]
    //菊に盃を含んだ役の確認
    public void Ippai()
    {
        //花見で一杯
        List<CardInfomation> hanamizake = new() { _cardDict[301], _cardDict[901] };
        //月見で一杯
        List<CardInfomation> tsukimizake = new() { _cardDict[801], _cardDict[901] };
        //両方
        List<CardInfomation> hanamiTsukimi = new() { _cardDict[301], _cardDict[801], _cardDict[901] };
        //菊に盃を含まない
        List<CardInfomation> nonKiku = new() { _cardDict[301], _cardDict[801] };

        Assert.AreEqual(5, _handCategory.CalculationScore(hanamizake));
        Assert.AreEqual(5, _handCategory.CalculationScore(tsukimizake));
        Assert.AreEqual(10, _handCategory.CalculationScore(hanamiTsukimi));
        Assert.AreEqual(0, _handCategory.CalculationScore(nonKiku));
    }

    [Test]
    //10点札の役の確認
    public void Tane()
    {
        //猪鹿蝶
        List<CardInfomation> inoshikacho = new() { _cardDict[601], _cardDict[701], _cardDict[1001] };
        //タネ5枚
        List<CardInfomation> tane = new() { _cardDict[501], _cardDict[802], _cardDict[1102], _cardDict[201], _cardDict[401] };
        //猪鹿蝶を含むタネ5枚
        List<CardInfomation> taneInInoshikacho = new() { _cardDict[601], _cardDict[701], _cardDict[1001], _cardDict[201], _cardDict[401] };
        //菊に盃を含んだタネ
        List<CardInfomation> taneInKiku = new() { _cardDict[501], _cardDict[802], _cardDict[901], _cardDict[201], _cardDict[401] };
        //タネ4枚
        List<CardInfomation> fourCard = new() { _cardDict[501], _cardDict[802], _cardDict[1102], _cardDict[201] };

        Assert.AreEqual(5, _handCategory.CalculationScore(inoshikacho));
        Assert.AreEqual(1, _handCategory.CalculationScore(tane));
        Assert.AreEqual(7, _handCategory.CalculationScore(taneInInoshikacho));
        Assert.AreEqual(1, _handCategory.CalculationScore(taneInKiku));
        Assert.AreEqual(0, _handCategory.CalculationScore(fourCard));
    }

    [Test]
    //5点札の役の確認
    public void Tan()
    {
        //全てのタン
        List<CardInfomation> allTan = new() { _cardDict[102], _cardDict[202], _cardDict[302], _cardDict[402], _cardDict[502], _cardDict[602], 
            _cardDict[702], _cardDict[902], _cardDict[1002], _cardDict[1103] };
        //赤短青短
        List<CardInfomation> akatanAotan = new() { _cardDict[102], _cardDict[202], _cardDict[302], _cardDict[602], _cardDict[902], _cardDict[1002] };
        //赤短青短とタン1枚
        List<CardInfomation> akatanAotanPlusOne = new() { _cardDict[102], _cardDict[202], _cardDict[302], _cardDict[602], _cardDict[902], _cardDict[1002], _cardDict[402] };
        //赤短
        List<CardInfomation> akatan = new() { _cardDict[102], _cardDict[202], _cardDict[302] };
        //赤短とタン1枚
        List<CardInfomation> akatanPlusOne = new() { _cardDict[102], _cardDict[202], _cardDict[302], _cardDict[402] };
        //青短
        List<CardInfomation> aotan = new() { _cardDict[602], _cardDict[902], _cardDict[1002] };
        //青短とタン1枚
        List<CardInfomation> aotanPlusOne = new() { _cardDict[602], _cardDict[902], _cardDict[1002], _cardDict[402] };
        //タン5枚
        List<CardInfomation> tan = new() { _cardDict[102], _cardDict[202], _cardDict[402], _cardDict[602], _cardDict[902] };
        //タン4枚
        List<CardInfomation> fourCard = new() { _cardDict[102], _cardDict[202], _cardDict[402], _cardDict[602] };

        Assert.AreEqual(14, _handCategory.CalculationScore(allTan));
        Assert.AreEqual(10, _handCategory.CalculationScore(akatanAotan));
        Assert.AreEqual(11, _handCategory.CalculationScore(akatanAotanPlusOne));
        Assert.AreEqual(5, _handCategory.CalculationScore(akatan));
        Assert.AreEqual(5, _handCategory.CalculationScore(aotan));
        Assert.AreEqual(6, _handCategory.CalculationScore(akatanPlusOne));
        Assert.AreEqual(6, _handCategory.CalculationScore(aotanPlusOne));
        Assert.AreEqual(1, _handCategory.CalculationScore(tan));
        Assert.AreEqual(0, _handCategory.CalculationScore(fourCard));
    }

    [Test]
    //1点札の役の確認
    public void Kasu()
    {
        //カス10枚
        List<CardInfomation> kasu = new() { _cardDict[103], _cardDict[104], _cardDict[203], _cardDict[204], _cardDict[303], _cardDict[304],
                                            _cardDict[403],_cardDict[404],_cardDict[503],_cardDict[504]};
        //カス11枚
        List<CardInfomation> kasuPlusOne = new() { _cardDict[103], _cardDict[104], _cardDict[203], _cardDict[204], _cardDict[303], _cardDict[304],
                                            _cardDict[403],_cardDict[404],_cardDict[503],_cardDict[504], _cardDict[603]};
        //菊に盃を含んだカス
        List<CardInfomation> kasuInKiku = new() { _cardDict[103], _cardDict[104], _cardDict[203], _cardDict[204], _cardDict[303], _cardDict[304],
                                            _cardDict[403],_cardDict[404],_cardDict[503],_cardDict[901]};
        //カス9枚
        List<CardInfomation> nineCards = new() { _cardDict[103], _cardDict[104], _cardDict[203], _cardDict[204], _cardDict[303], _cardDict[304],
                                            _cardDict[403],_cardDict[404],_cardDict[503]};

        Assert.AreEqual(1, _handCategory.CalculationScore(kasu));
        Assert.AreEqual(2, _handCategory.CalculationScore(kasuPlusOne));
        Assert.AreEqual(1, _handCategory.CalculationScore(kasuInKiku));
        Assert.AreEqual(0, _handCategory.CalculationScore(nineCards));
    }
}
