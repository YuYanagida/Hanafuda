using Hanafuda.Card;
using Hanafuda.Entity;
using Hanafuda.Main.Player;
using MackySoft.Navigathena.SceneManagement.VContainer;
using VContainer;
using VContainer.Unity;
using UnityEngine;

namespace Hanafuda.Main
{
    public class HanafudaLifetimeScope : LifetimeScope
    {
        [SerializeField] private CardInfoSO _cardInfoSO;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<ObjectManager>();
            builder.RegisterComponentInHierarchy<UIManager>();
            builder.RegisterComponentInHierarchy<YakuAnimationManager>();

            builder.Register<CardModel>(Lifetime.Singleton);
            builder.Register<Field>(Lifetime.Singleton);
            builder.Register<HandCategory>(Lifetime.Singleton);
            builder.Register<Installer>(Lifetime.Singleton).WithParameter(_cardInfoSO);
            builder.Register<StateContext>(Lifetime.Singleton);
            builder.Register<PlayerTurnState>(Lifetime.Transient);
            builder.Register<NPCTurnState>(Lifetime.Singleton);

            builder.RegisterSceneLifecycle<EntryPoint>();
        }
    }
}