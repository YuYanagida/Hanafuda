using MackySoft.Navigathena.SceneManagement;
using MackySoft.Navigathena.Transitions;
using static Hanafuda.SceneManagement.ResultTransitionDirectorBenaviour;
using static Hanafuda.SceneManagement.StartTransitionDirectorBehaviour;

namespace Hanafuda.SceneManagement
{
    public class SceneName
    {
        public static readonly string TitileSceneName = "000_TitleScene";
        public static readonly string GameSceneName = "020_MainScene";
        public static readonly string ResultSceneName = "030_resultScene";
        public static readonly string TransitonSceneName = "100_LoadScene";

        public static readonly ISceneIdentifier TitleSceneIdentifier = new BuiltInSceneIdentifier(TitileSceneName);
        public static readonly ISceneIdentifier GameSceneIdentifier = new BuiltInSceneIdentifier(GameSceneName);
        public static readonly ISceneIdentifier ResultSceneIdentifier = new BuiltInSceneIdentifier(ResultSceneName);

        private static readonly ISceneIdentifier _transitonIdentifier = new BuiltInSceneIdentifier(TransitonSceneName);
        public static readonly ITransitionDirector StartTransitionDirector = new StartTransitionDirector(_transitonIdentifier);
        public static readonly ITransitionDirector ResultTransitionDirector = new ResultTransitionDirector(_transitonIdentifier);
    }
}