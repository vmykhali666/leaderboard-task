using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;

namespace Core.Helpers.ImageLoader
{
    public sealed class SpriteLoader : IAsyncImageLoader, IDisposable
    {
        private readonly Dictionary<string, Sprite> m_Cache = new();
        private readonly object m_Lock = new();

        public event Action<string, float> OnProgress;
        public event Action<string, Exception> OnError;

        /// <summary>
        /// Loads sprite from URL asynchronously. Uses in-memory cache to avoid re-downloading.
        /// </summary>
        public async Task<Sprite> LoadAsync(string url, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(url))
            {
                var ex = new ArgumentException("URL cannot be null or empty");
                OnError?.Invoke(url, ex);
                throw ex;
            }

            lock (m_Lock)
            {
                if (m_Cache.TryGetValue(url, out var cached))
                    return cached;
            }

            using var request = UnityWebRequestTexture.GetTexture(url);
            var operation = request.SendWebRequest();

            try
            {
                while (!operation.isDone)
                {
                    ct.ThrowIfCancellationRequested();
                    OnProgress?.Invoke(url, operation.progress);
                    await Task.Delay(50, ct);
                }

#if UNITY_2020_1_OR_NEWER
                if (request.result != UnityWebRequest.Result.Success)
#else
            if (request.isNetworkError || request.isHttpError)
#endif
                {
                    var ex = new Exception($"Failed to load sprite from {url}: {request.error}");
                    OnError?.Invoke(url, ex);
                    throw ex;
                }

                var tex = DownloadHandlerTexture.GetContent(request);
                if (tex == null)
                    throw new Exception($"Texture content is null for {url}");

                var sprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f);

                lock (m_Lock)
                {
                    m_Cache[url] = sprite;
                }

                return sprite;
            }
            catch (Exception ex)
            {
                if (ex is not OperationCanceledException)
                    OnError?.Invoke(url, ex);
                throw;
            }
        }

        public void Dispose()
        {
            foreach (var sprite in m_Cache.Values)
            {
                if (sprite != null)
                    Object.Destroy(sprite);
            }

            m_Cache.Clear();
        }
    }
}