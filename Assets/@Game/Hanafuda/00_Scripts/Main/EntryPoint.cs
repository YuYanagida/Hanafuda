using Cysharp.Threading.Tasks;
using Hanafuda.Card;
using Hanafuda.Entity;
using Hanafuda.Main.Player;
using Hanafuda.SceneManagement;
using MackySoft.Navigathena;
using MackySoft.Navigathena.SceneManagement;
using MackySoft.Navigathena.SceneManagement.VContainer;
using R3;
using System;
using System.Threading;
using UnityEngine;
using VContainer;

namespace Hanafuda.Main
{
    public class EntryPoint : SceneLifecycleBase
    {
        private Installer _installer;
        private ObjectManager _objectManager;
        private UIManager _uiManager;
        private YakuAnimationManager _animationManager;
        private Field _field;
        private StateContext _stateContext;
        private PlayerTurnState _playerTurnState;
        private NPCTurnState _npcTurnState;

        private ResultSceneData _scoreData = new();
        private CancellationTokenSource _cancellationTokenSource = new();
        private CancellationToken _token;
        private Months _month;
        private Months _finalMonth;
        private int _playerTotalScore;
        private int _npcTotalScore;
        private TurnStateType _firstPlayer;

        private static readonly string DEAL_SE = "Card_Deal";
        private static readonly string BGM = "BGM2";

        [Preserve, Inject]
        public EntryPoint(Installer installer, ObjectManager objectManager, UIManager uiManager, 
            YakuAnimationManager animationManager, Field field, StateContext stateContext, PlayerTurnState playerTurnState, NPCTurnState npcTurnState)
        {
            _installer = installer;
            _objectManager = objectManager;
            _uiManager = uiManager;
            _animationManager = animationManager;
            _field = field;
            _stateContext = stateContext;
            _playerTurnState = playerTurnState;
            _npcTurnState = npcTurnState;
        }



        //遷移アニメーション開始前
        protected override async UniTask OnInitialize(ISceneDataReader reader, IProgress<IProgressDataStore> progress, CancellationToken cancellationToken)
        {
            Debug.Log("メインシーン移動");
            _token = _cancellationTokenSource.Token;

            if (reader.TryRead(out InGameSceneData monthData))
            {
                _month = monthData.CurrentMonth;
                _finalMonth = monthData.FinalMonth;
                _playerTotalScore = monthData.PlayerTotalScore;
                _npcTotalScore = monthData.NPCTotalScore;
                _firstPlayer = monthData.FirstPlayer;
            }
            _uiManager.SetTotalScoreText(_playerTotalScore.ToString(), _npcTotalScore.ToString());

            Debug.Log("SO読み込み");
            await _installer.Init();

            _playerTurnState.Init();
            _npcTurnState.Init();
        }

        //遷移アニメーション終了後
        protected override async UniTask OnEnter(ISceneDataReader reader, CancellationToken cancellationToken)
        {
            AudioManager.Instance.SE.Play(DEAL_SE);
            //場とプレイヤーに4枚ずつ計８枚カードを配る
            for (int i = 0; i < 2; i++)
            {
                await _field.SetField();
                await _playerTurnState.SetHand();
                await _npcTurnState.SetHand();
            }

            _objectManager.EnableSortingGroup(false);

            _playerTurnState.KoikoiRX.Subscribe(_ =>
            {
                _npcTurnState.OtherPlayerIsKoikoi();
            });

            _npcTurnState.KoikoiRX.Subscribe(_ =>
            {
                _playerTurnState.OtherPlayerIsKoikoi();
            });

            Observable.Merge(_playerTurnState.WinRX, _npcTurnState.WinRX)
                .SubscribeAwait(async (value, ct) =>
                {
                    if (value.playerType == TurnStateType.PlayerTurn)
                        _playerTotalScore += value.score;
                    else
                        _npcTotalScore += value.score;

                    _scoreData.Score = value.score;
                    _scoreData.PlayerTotalScore = _playerTotalScore;
                    _scoreData.NPCTotalScore = _npcTotalScore;
                    _scoreData.Month = _month;
                    _scoreData.Winner = value.playerType;
                    _scoreData.IsFinal = _month == _finalMonth;

                    //終了アニメーション
                    await _animationManager.FinishAnimation(_month);

                    //リザルトシーン移動
                    await GlobalSceneNavigator.Instance.Push(SceneName.ResultSceneIdentifier, SceneName.ResultTransitionDirector, _scoreData);
                }).RegisterTo(_token);

            //対局開始アニメーション
            await _animationManager.StartAnimation(_month);

            AudioManager.Instance.BGM.Play(BGM);
            _stateContext.Init(_playerTurnState, _npcTurnState, _firstPlayer);
        }

        protected override async UniTask OnFinalize(ISceneDataWriter writer, IProgress<IProgressDataStore> progress, CancellationToken cancellationToken)
        {
            await UniTask.Yield();

            var month = (int)_month;
            month++;
            writer.Write(new InGameSceneData
            {
                CurrentMonth = (Months)month,
                FinalMonth = _finalMonth,
                PlayerTotalScore = _playerTotalScore,
                NPCTotalScore = _npcTotalScore,
                FirstPlayer = _firstPlayer == TurnStateType.PlayerTurn ? TurnStateType.NPCTurn : TurnStateType.PlayerTurn
            });
        }

        protected override void DisposeCore()
        {
            _cancellationTokenSource.Cancel();
        }
    }
}