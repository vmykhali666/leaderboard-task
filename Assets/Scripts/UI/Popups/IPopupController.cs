using System;
using System.Threading;
using System.Threading.Tasks;

namespace UI.Popups
{
    public interface IPopupController : IDisposable
    {
        public Task ShowAsync(CancellationToken cancellationToken = default);
        public Task HideAsync(CancellationToken cancellationToken = default);
    }
}