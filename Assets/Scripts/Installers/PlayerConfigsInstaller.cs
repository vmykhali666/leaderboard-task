using Core.Configs;
using UnityEngine;
using Zenject;

namespace Installers
{
    [CreateAssetMenu(menuName = "Installers/PlayerConfigsInstaller")]
    public class PlayerConfigsInstaller : ScriptableObjectInstaller<PlayerConfigsInstaller>
    {
        [SerializeField] private PlayerConfigs _playerConfigs;

        public override void InstallBindings()
        {
            Container.Bind<PlayerConfigs>().FromInstance(_playerConfigs).AsSingle();
        }
    }
}