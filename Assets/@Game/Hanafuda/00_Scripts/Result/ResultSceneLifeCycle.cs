using Cysharp.Threading.Tasks;
using MackySoft.Navigathena;
using MackySoft.Navigathena.SceneManagement;
using MackySoft.Navigathena.SceneManagement.VContainer;
using System;
using System.Threading;
using R3;
using VContainer;
using Hanafuda.Main.Player;
using Hanafuda.Entity;
using Hanafuda.SceneManagement;

namespace Hanafuda.Result
{
    public class ResultSceneLifeCycle : SceneLifecycleBase
    {
        private ResultView _resultView;

        public int Score { get; private set; }
        public int NPCScore { get; private set; }
        private TurnStateType _winner;
        private Months _month;
        private int _playerTotalScore;
        private int _npcTotalScore;
        private bool _isFinal;

        [Preserve, Inject]
        public ResultSceneLifeCycle(ResultView resultView)
        {
            _resultView = resultView;
        }

        protected override async UniTask OnInitialize(ISceneDataReader reader, IProgress<IProgressDataStore> progress, CancellationToken cancellationToken)
        {
            await UniTask.Yield();

            if (reader.TryRead(out ResultSceneData scoreData))
            {
                Score = scoreData.Score;
                _month = scoreData.Month;
                _playerTotalScore = scoreData.PlayerTotalScore;
                _npcTotalScore = scoreData.NPCTotalScore;
                _winner = scoreData.Winner;
                _isFinal = scoreData.IsFinal;
            }

            _resultView.SetMonth(_month);

            if (_winner == TurnStateType.PlayerTurn)
                _resultView.SetMonthScore(Score, 0);
            else
                _resultView.SetMonthScore(0, Score);

            _resultView.SetTotalScore(_playerTotalScore, _npcTotalScore);

            _resultView.IsWin(Winner());

            _resultView.TransitionButton.SubscribeAwait(async (_, ct) =>
            {
                await TransitionScene();
            }).RegisterTo(cancellationToken);
        }

        private string Winner()
        {
            return (_playerTotalScore - _npcTotalScore) switch
            {
                > 0 => _isFinal ? "èüÇø" : "óDê®",
                0 => "à¯Ç´ï™ÇØ",
                < 0 => _isFinal ? "ïâÇØ" : "óÚê®"
            };
        }

        private async UniTask TransitionScene()
        {

            if (_isFinal)
            {
                await GlobalSceneNavigator.Instance.Change(SceneName.TitleSceneIdentifier);
            }

            else
                await GlobalSceneNavigator.Instance.Pop(SceneName.StartTransitionDirector);
        }

#if UNITY_EDITOR
        protected override UniTask OnEditorFirstPreInitialize(ISceneDataWriter writer, CancellationToken cancellationToken)
        {
            writer.Write(new ResultSceneData
            {
                Score = 14,
                PlayerTotalScore = 0,
                NPCTotalScore = 0,
                Month = Months.January,
                Winner = TurnStateType.PlayerTurn
            });


            return UniTask.CompletedTask;
        }
#endif
    }
}