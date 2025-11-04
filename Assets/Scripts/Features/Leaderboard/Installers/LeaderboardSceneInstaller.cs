using Core.Factories;
using Core.Helpers.ImageLoader;
using Features.Leaderboard.Runtime;
using UI.Root;
using UI.SimplePopupManager.Services;
using Zenject;

namespace Features.Leaderboard.Installers
{
    public class LeaderboardSceneInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IPopupManagerService>().To<PopupManagerService>().AsSingle();
            Container.Bind<ILeaderboardService>().To<ResourcesLeaderboardService>().AsSingle();

            Container.Bind<IAsyncPrefabFactory>().To<AddressablesPrefabsAsyncFactory>().AsSingle();

            Container.BindInterfacesTo<LeaderboardPopupController>().AsSingle();

            Container.BindInterfacesTo<SpriteLoader>().AsSingle();

            Container.Bind<IRootUI>().FromComponentInHierarchy().AsSingle();
        }
    }
}