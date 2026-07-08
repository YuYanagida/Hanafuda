using R3;
using Unity.Behavior;

namespace Hanafuda.Main.Player
{
    public interface ITurnState
    {
        public TurnStateType TurnStateType { get; }
        public Observable<TurnStateType> NextStateRX { get; }

        public void OnStateBegin();
        public void Update();
        public void OnStateEnd();
        public void OtherPlayerIsKoikoi();
    }
}

namespace Hanafuda.Main.Player
{
    [BlackboardEnum]
    public enum TurnStateType
    {
        PlayerTurn,
        NPCTurn
    }
}