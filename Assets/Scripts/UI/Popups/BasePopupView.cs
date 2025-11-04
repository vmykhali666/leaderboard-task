using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace UI.Popups
{
    /// <summary>
    /// An abstract base class for implementing popup views in a Unity environment.
    /// Provides basic functionality for showing, hiding, and disposing of the view.
    /// Implements the <see cref="IPopupView"/> interface for popup management behavior.
    /// </summary>
    public abstract class BasePopupView : MonoBehaviour, IPopupView, IDisposable
    {
        /// <summary>
        /// Asynchronously displays the popup view by enabling its associated GameObject.
        /// Easy way to add animation to all popups in the future and override this if needed.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public virtual Task ShowAsync(CancellationToken cancellationToken = default)
        {
            gameObject.SetActive(true);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Asynchronously hides the popup view by disabling its associated GameObject.
        /// Can be overridden to implement specific hide animations or behavior for derived classes.
        /// </summary>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public virtual Task HideAsync(CancellationToken cancellationToken = default)
        {
            gameObject.SetActive(false);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Kill tweeners, free resources, and perform any necessary cleanup when the popup view is disposed of.
        /// </summary>
        public virtual void Dispose()
        {
        }
    }
}