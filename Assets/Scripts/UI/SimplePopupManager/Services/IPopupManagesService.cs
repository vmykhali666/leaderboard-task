//© 2023 Sophun Games LTD. All rights reserved.
//This code and associated documentation are proprietary to Sophun Games LTD.
//Any use, reproduction, distribution, or release of this code or documentation without the express permission
//of Sophun Games LTD is strictly prohibited and could be subject to legal action.

using System.Threading;
using System.Threading.Tasks;
using UI.Popups;

namespace UI.SimplePopupManager.Services
{
    public interface IPopupManagerService
    {
        public bool TryGetController<T>(out T controller) where T : IPopupController;
        public Task ShowAsync<T>(CancellationToken ct = default) where T : IPopupController;
        public Task HideAsync<T>(CancellationToken ct = default) where T : IPopupController;
    }
}