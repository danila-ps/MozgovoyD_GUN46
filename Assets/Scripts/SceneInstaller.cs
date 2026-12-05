using Zenject;

namespace Netologia.Tactics
{
    public class SceneInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            var controls = new Controls();
            Container.BindInstance(controls);
            Container.BindInstance(controls.Game);

            Container.Bind<Battlefield>().FromComponentInHierarchy().AsSingle();
            Container.Bind<PlayerController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<BattleController>().FromComponentInHierarchy().AsSingle();
            Container.Bind<IHUDHandler>().To<HUD>().FromComponentInHierarchy().AsSingle();
            Container.Bind<ISharedData>().To<SharedData>().AsSingle();
        }
    }
}
