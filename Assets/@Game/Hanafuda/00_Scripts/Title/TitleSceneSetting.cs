using Hanafuda.Entity;
using Hanafuda.Main.Player;
using R3;
using System;
using VContainer;

namespace Hanafuda.Title
{
    public class TitleSceneSetting
    {
        private TitleSceneView _view;

        private Subject<Months> _monthCountSubject = new();
        private Subject<TurnStateType> _firstPlayerSubject = new();

        public Observable<Unit> PlayButtonRX => _view.PlayButtonRX;
        public Observable<Months> MonthsCountRX => _monthCountSubject;
        public Observable<TurnStateType> FirstPlayerRX => _firstPlayerSubject;

        [Preserve, Inject]
        public TitleSceneSetting(TitleSceneView view)
        {
            _view = view;
        }

        public void Init()
        {
            _view.SettingRX.Subscribe(_ =>
            {
                _view.SettingPanelActive(true);
            });
            _view.CloseRX.Subscribe(_ =>
            {
                _view.SettingPanelActive(false);
            });

            for (int i = 0; i < _view.Toggles.Length; i++)
            {
                int j = i;

                _view.Toggles[i].Subscribe(_ =>
                {
                    var month = j switch
                    {
                        0 => Months.January,
                        1 => Months.March,
                        2 => Months.June,
                        3 => Months.December,
                        _ => Months.January
                    };

                    _monthCountSubject.OnNext(month);
                });
            }

            for (int i = 0; i < _view.FirstPlayerToggles.Length; i++)
            {
                int j = i;

                _view.FirstPlayerToggles[i].Subscribe(_ =>
                {
                    var firstPlayer = j switch
                    {
                        0 => TurnStateType.PlayerTurn,
                        1 => TurnStateType.NPCTurn,
                        _ => (TurnStateType)UnityEngine.Random.Range(0, Enum.GetValues(typeof(TurnStateType)).Length)
                    };

                    _firstPlayerSubject.OnNext(firstPlayer);
                });
            }
        }
    }
}