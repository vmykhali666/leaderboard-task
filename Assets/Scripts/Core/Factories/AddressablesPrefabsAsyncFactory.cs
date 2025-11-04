using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Zenject;

namespace Core.Factories
{
    public class AddressablesPrefabsAsyncFactory : IAsyncPrefabFactory
    {
        private readonly DiContainer m_Container;

        public AddressablesPrefabsAsyncFactory(DiContainer container)
        {
            m_Container = container;
        }

        public async Task<TComponent> CreateAsync<TComponent>(string prefabName, Transform parent = null,
            bool isActive = false,
            CancellationToken cancellationToken = default)
        {
            var handle = Addressables.InstantiateAsync(prefabName, parent);
            await handle.Task;

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Debug.LogError($"Failed to instantiate prefab: {prefabName}");
                return default;
            }

            if (cancellationToken.IsCancellationRequested)
            {
                Addressables.ReleaseInstance(handle.Result);
                return default;
            }

            var instance = handle.Result;
            instance.SetActive(isActive);

            var component = instance.GetComponent<TComponent>();
            if (component == null)
            {
                Debug.LogError($"Failed to get component {typeof(TComponent)} from prefab: {prefabName}");
                Addressables.ReleaseInstance(handle.Result);
                return default;
            }

            m_Container.Inject(component);

            return component;
        }

        public void Release(Object instance)
        {
            if (instance == null)
                return;

            if (instance is GameObject go)
            {
                try
                {
                    Addressables.ReleaseInstance(go);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[AddressablesFactory] Failed to release instance: {e.Message}");
                }
            }
            else
            {
                Debug.LogWarning(
                    $"[AddressablesFactory] Tried to release non-GameObject instance of type {instance.GetType().Name}");
            }
        }
    }
}