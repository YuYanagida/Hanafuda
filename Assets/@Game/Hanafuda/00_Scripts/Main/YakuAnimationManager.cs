using Cysharp.Threading.Tasks;
using DG.Tweening;
using Hanafuda.Entity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Hanafuda.Main
{
    public class YakuAnimationManager : MonoBehaviour
    {
        [SerializeField] private Image _panel;
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Image _koikoiPanel;
        [SerializeField] private TextMeshProUGUI _koikoiText;
        [SerializeField] private Image _finishPanel;
        [SerializeField] private TextMeshProUGUI _finishText;

        private static readonly string START_SE = "Enter";
        private static readonly string YAKU_SE = "Yaku";

        private void Start()
        {
            //HandCategory.YakuEvent += YakuEvent;
        }

        public async UniTask YakuEvent(Yaku yaku)
        {
            if (yaku == Yaku.–ð–³‚µ) return;

            _text.text = yaku.ToString();

            AudioManager.Instance.SE.Play(YAKU_SE);

            await UniTask.WaitForSeconds(.3f);

            await DOTween.Sequence()
                .Append(_panel.DOFade(.5f, .2f))
                .Join(_text.DOFade(1, .2f))
                .AppendInterval(2)
                .Append(_panel.DOFade(0, .1f))
                .Join(_text.DOFade(0, .1f))
                .ToUniTask(cancellationToken: destroyCancellationToken);
        }

        public async UniTask KoikoiAnimation()
        {
            await DOTween.Sequence()
                .Append(_koikoiPanel.DOFade(.5f, .2f))
                .Join(_koikoiText.DOFade(1, .2f))
                .AppendInterval(1)
                .Append(_koikoiPanel.DOFade(0, .1f))
                .Join(_koikoiText.DOFade(0, .1f))
                .ToUniTask(cancellationToken: destroyCancellationToken);
        }

        public async UniTask StartAnimation(Months month)
        {
            _finishText.text = $"{SetFinishTest(month)}íŠJŽn";

            AudioManager.Instance.SE.Play(START_SE);

            await UniTask.WaitForSeconds(.3f);

            await DOTween.Sequence()
                .Append(_finishPanel.DOFade(.5f, .3f))
                .Join(_finishText.DOFade(1, .3f))
                .AppendInterval(2)
                .Append(_finishPanel.DOFade(0, .1f))
                .Join(_finishText.DOFade(0, .1f))
                .ToUniTask(cancellationToken: destroyCancellationToken);

            await UniTask.WaitForSeconds(.3f);
        }

        public async UniTask FinishAnimation(Months month)
        {
            _finishText.text = $"{SetFinishTest(month)}íI—¹";

            AudioManager.Instance.SE.Play(START_SE);

            await UniTask.WaitForSeconds(.3f);

            await DOTween.Sequence()
                .Append(_finishPanel.DOFade(.5f, .2f))
                .Join(_finishText.DOFade(1, .2f))
                .AppendInterval(2)
                .ToUniTask(cancellationToken: destroyCancellationToken);
        }

        private string SetFinishTest(Months month)
        {
            return month switch
            {
                Months.January => "–rŒŽ",
                Months.February => "”@ŒŽ",
                Months.March => "–í¶",
                Months.April => "‰KŒŽ",
                Months.May => "ŽHŒŽ",
                Months.June => "…–³ŒŽ",
                Months.July => "•¶ŒŽ",
                Months.August => "—tŒŽ",
                Months.September => "’·ŒŽ",
                Months.October => "_–³ŒŽ",
                Months.November => "‘šŒŽ",
                Months.December => "Žt‘–",
                _ => ""
            };
        }

        private void OnDestroy()
        {
            //HandCategory.YakuEvent -= YakuEvent;
        }
    }
}