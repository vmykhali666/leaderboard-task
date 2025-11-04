using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Core.Factories
{
    public interface IAsyncPrefabFactory
    {
        public Task<TComponent> CreateAsync<TComponent>(string prefabName,
            Transform parent = null,
            bool isActive = false,
            CancellationToken cancellationToken = default);

        void Release(Object instance);
    }
}