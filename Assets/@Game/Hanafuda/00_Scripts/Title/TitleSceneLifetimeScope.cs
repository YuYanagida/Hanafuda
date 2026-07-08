using MackySoft.Navigathena.SceneManagement.VContainer;
using VContainer;
using VContainer.Unity;

namespace Hanafuda.Title
{
    public class TitleSceneLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<TitleSceneView>();
            builder.Register<TitleSceneSetting>(Lifetime.Singleton);
            builder.RegisterSceneLifecycle<TitleSceneLifeCycle>();
        }
    }
}