using MackySoft.Navigathena.SceneManagement.VContainer;
using VContainer;
using VContainer.Unity;

namespace Hanafuda.Result
{
    public class ResultSceneLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<ResultView>();
            builder.RegisterSceneLifecycle<ResultSceneLifeCycle>();
        }
    }
}