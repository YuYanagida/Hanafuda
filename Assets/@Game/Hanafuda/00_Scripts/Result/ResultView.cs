using Hanafuda.Entity;
using MackySoft.Navigathena.SceneManagement;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

namespace Hanafuda.Result
{
    public class ResultView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _playerScore;
        [SerializeField] private TextMeshProUGUI _playerTotalScore;
        [SerializeField] private TextMeshProUGUI _npcScore;
        [SerializeField] private TextMeshProUGUI _npcTotalScore;
        [SerializeField] private TextMeshProUGUI _monthText;

        [SerializeField] private TextMeshProUGUI _winLoseText;
        [SerializeField] private Button _transitionButton;

        public Observable<Unit> TransitionButton => _transitionButton.OnClickAsObservable();

        private void Start()
        {
            _playerScore.text = "";
            _npcScore.text = "";
        }

        public void SetMonthScore(int playerScore, int npcScore)
        {
            _playerScore.text += $"{playerScore.ToString()}“_";
            _npcScore.text += $"{npcScore.ToString()}“_";
        }

        public void SetTotalScore(int playerScore, int npcScore)
        {
            _playerTotalScore.text = playerScore.ToString();
            _npcTotalScore.text = npcScore.ToString();
        }

        public void SetMonth(Months month)
        {
            _monthText.text = month switch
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

        public void IsWin(string winner)
        {
            _winLoseText.text = winner;
        }
    }
}