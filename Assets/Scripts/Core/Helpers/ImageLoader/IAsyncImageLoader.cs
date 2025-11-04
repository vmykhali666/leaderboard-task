using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Core.Helpers.ImageLoader
{
    public interface IAsyncImageLoader
    {
        Task<Sprite> LoadAsync(string url, CancellationToken ct = default);

        /// <summary>
        /// Event triggered to report the progress of an asynchronous image loading operation.
        /// </summary>
        /// <remarks>
        /// The event provides two parameters: the URL of the image being loaded as a string,
        /// and the progress of the loading task as a float value ranging from 0.0 to 1.0.
        /// This event is useful for monitoring and updating UI elements, such as progress bars,
        /// to reflect the loading status of the operation.
        /// </remarks>
        event Action<string, float> OnProgress;

        event Action<string, Exception> OnError;
    }
}