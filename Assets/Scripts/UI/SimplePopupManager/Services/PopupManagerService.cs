//© 2023 Sophun Games LTD. All rights reserved.
//This code and associated documentation are proprietary to Sophun Games LTD.
//Any use, reproduction, distribution, or release of this code or documentation without the express permission
//of Sophun Games LTD is strictly prohibited and could be subject to legal action.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UI.Popups;

namespace UI.SimplePopupManager.Services
{
    /// <summary>
    ///     Manages popups, providing functionality for opening, closing
    /// </summary>
    public class PopupManagerService : IPopupManagerService
    {
        private readonly Dictionary<Type, IPopupController> _controllers;

        public PopupManagerService(List<IPopupController> controllers)
        {
            _controllers = new Dictionary<Type, IPopupController>();
            foreach (var controller in controllers)
            {
                _controllers[controller.GetType()] = controller;
            }
        }

        public async Task ShowAsync<T>(CancellationToken ct = default)
            where T : IPopupController
        {
            if (_controllers.TryGetValue(typeof(T), out var ctrl))
            {
                await ctrl.ShowAsync(ct);
            }
            else
            {
                UnityEngine.Debug.LogWarning($"Popup controller {typeof(T).Name} not registered.");
            }
        }

        public async Task HideAsync<T>(CancellationToken ct = default)
            where T : IPopupController
        {
            if (_controllers.TryGetValue(typeof(T), out var ctrl))
            {
                await ctrl.HideAsync(ct);
            }
        }

        public bool TryGetController<T>(out T controller) where T : IPopupController
        {
            if (_controllers.TryGetValue(typeof(T), out var ctrl))
            {
                controller = (T)ctrl;
                return true;
            }

            controller = default;
            return false;
        }
    }
}