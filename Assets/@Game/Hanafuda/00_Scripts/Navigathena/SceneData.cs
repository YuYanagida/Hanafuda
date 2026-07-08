using Hanafuda.Entity;
using Hanafuda.Main.Player;
using MackySoft.Navigathena.SceneManagement;

public class SceneData { }

namespace Hanafuda.SceneManagement
{
    public class ResultSceneData : ISceneData
    {
        public int Score;
        public int PlayerTotalScore;
        public int NPCTotalScore;
        public TurnStateType Winner;
        public Months Month;
        public bool IsFinal;


    }
}

namespace Hanafuda.SceneManagement
{
    public class InGameSceneData : ISceneData
    {
        public Months CurrentMonth;
        public Months FinalMonth;
        public int PlayerTotalScore;
        public int NPCTotalScore;
        public TurnStateType FirstPlayer;
    }
}