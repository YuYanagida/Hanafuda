using Hanafuda.Entity;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Hanafuda.Main
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject _uiPannel;
        [SerializeField] private Button _koikoiButton;
        [SerializeField] private Button _finishButton;
        [SerializeField] private TextMeshProUGUI _currentTurnText;
        [SerializeField] private TextMeshProUGUI _npcTotalScoreText;
        [SerializeField] private TextMeshProUGUI _playerTotalScoreText;

        private Subject<CardInfomation> _cardSubject = new();
        private Subject<bool> _isKoikoiSubject = new();

        public R3.Observable<CardInfomation> CardRX => _cardSubject;
        public R3.Observable<bool> IsKoikoiRX => _isKoikoiSubject;
        public GameObject UIPannel => _uiPannel;

        private void Start()
        {
            _koikoiButton.OnClickAsObservable().Subscribe(_ => _isKoikoiSubject.OnNext(true));
            _finishButton.OnClickAsObservable().Subscribe(_ => _isKoikoiSubject.OnNext(false));
        }

        public void SetTotalScoreText(string playerTotalScoreText, string npcTotalScoreText)
        {
            _playerTotalScoreText.text = $"あなたのスコア : {playerTotalScoreText}";
            _npcTotalScoreText.text = $"あいてのスコア : {npcTotalScoreText}";
        }

        public void ChangeCurrentTurnText(string text)
        {
            _currentTurnText.text = text;
        }
    }
}