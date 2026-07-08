using Cysharp.Threading.Tasks;
using MackySoft.Navigathena;
using MackySoft.Navigathena.SceneManagement;
using MackySoft.Navigathena.SceneManagement.VContainer;
using System;
using System.Threading;
using R3;
using VContainer;
using Hanafuda.SceneManagement;
using Hanafuda.Entity;
using Hanafuda.Main.Player;

namespace Hanafuda.Title
{
    public class TitleSceneLifeCycle : SceneLifecycleBase
    {
        private TitleSceneSetting _setting;

        private Months _month;
        private TurnStateType _firstPlayer;

        private static readonly string SUBMIT_SE = "Submit";

        [Preserve, Inject]
        public TitleSceneLifeCycle(TitleSceneSetting setting)
        {
            _setting = setting;
        }

        protected override async UniTask OnInitialize(ISceneDataReader reader, IProgress<IProgressDataStore> progress, CancellationToken cancellationToken)
        {
            await UniTask.Yield();

            AudioManager.Instance.BGM.Play("BGM3");

            _setting.Init();

            _setting.MonthsCountRX.Subscribe(month =>
            {
                _month = month;
                AudioManager.Instance.SE.Play(SUBMIT_SE);
            });

            _setting.FirstPlayerRX.Subscribe(firstPlayer =>
            {
                _firstPlayer = firstPlayer;
                AudioManager.Instance.SE.Play(SUBMIT_SE);
            });

            _setting.PlayButtonRX.Subscribe(_ =>
            {
                InGameSceneData gameData = new()
                {
                    CurrentMonth = Months.January,
                    FinalMonth = _month,
                    PlayerTotalScore = 0,
                    NPCTotalScore = 0,
                    FirstPlayer = _firstPlayer
                };

                GlobalSceneNavigator.Instance.Push(SceneName.GameSceneIdentifier, SceneName.StartTransitionDirector, gameData);
            });
        }
    }
}