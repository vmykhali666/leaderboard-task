using System.Threading;
using System.Threading.Tasks;

namespace UI.Popups
{
    public interface IPopupView
    {
        public Task ShowAsync(CancellationToken cancellationToken = default);
        public Task HideAsync(CancellationToken cancellationToken = default);
    }
}