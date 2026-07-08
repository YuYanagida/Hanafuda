using System.Collections.Generic;
using R3;
using VContainer;

namespace Hanafuda.Main.Player
{
    [Preserve]
    public class StateContext
    {
        private PlayerTurnState _playerTurnState;
        private NPCTurnState _npcTurnState;

        private ITurnState _currentState;    // 現在の状態

        // 状態のテーブル
        private Dictionary<TurnStateType, ITurnState> _stateTable = new();

        public Dictionary<TurnStateType, ITurnState> AccStateTable => _stateTable;

        public ITurnState CurrentState => _currentState;

        public void Init(PlayerTurnState player, NPCTurnState npc, TurnStateType initState)
        {
            if (_stateTable.Count != 0) return; // 何度も初期化しない
            _playerTurnState = player;
            _npcTurnState = npc;

            // 各状態選クラスの初期化
            Dictionary<TurnStateType, ITurnState> table = new()
        {
            { TurnStateType.PlayerTurn, _playerTurnState },
            { TurnStateType.NPCTurn, _npcTurnState }
        };
            _stateTable = table;
            foreach (var state in _stateTable.Values)
            {
                state.NextStateRX.Subscribe(state => ChangeState(state));
            }
            _currentState = _stateTable[initState];
            _currentState.OnStateBegin();
        }

        public void SetTable(TurnStateType type, ITurnState state)
        {
            _stateTable.Add(type, state);
        }

        // 別の状態に変更する
        public void ChangeState(TurnStateType next)
        {
            if (_stateTable == null) return; // 未初期化の時は無視
            if (_currentState == null || _currentState.TurnStateType == next)
            {
                return; // 同じ状態には遷移しない
            }
            // 退場 → 現在状態変更 → 入場
            var nextState = _stateTable[next];
            _currentState?.OnStateEnd();
            _currentState = nextState;
            _currentState.OnStateBegin();
        }

        public void Update() => _currentState?.Update();

    }
}