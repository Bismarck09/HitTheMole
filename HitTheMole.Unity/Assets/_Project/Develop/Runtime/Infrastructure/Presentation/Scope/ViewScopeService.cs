using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope
{
    public abstract class ViewScopeService<TViewCoordinator> : IDisposable
        where TViewCoordinator : class, IViewCoordinator
    {
        private readonly IEnumerable<TViewCoordinator> _coordinators;

        private CancellationTokenSource _scopeCancellation;
        private bool _wasActivated;
        private bool _isDeactivated;

        protected ViewScopeService(IEnumerable<TViewCoordinator> coordinators)
        {
            _coordinators = coordinators;
        }

        public async UniTask ActivateAsync(CancellationToken cancellationToken)
        {
            if (_wasActivated)
                throw new InvalidOperationException($"{GetType().Name} is already activated: UI scope activates once per its container lifetime, restart is a full scene transition");

            _wasActivated = true;
            _scopeCancellation = new CancellationTokenSource();

            foreach (TViewCoordinator coordinator in _coordinators)
                coordinator.OnActivated(_scopeCancellation.Token);

            using CancellationTokenSource linkedCancellation = CancellationTokenSource
                .CreateLinkedTokenSource(cancellationToken, _scopeCancellation.Token);
            CancellationToken linkedToken = linkedCancellation.Token;

            List<UniTask> bootstraps = new List<UniTask>();

            foreach (TViewCoordinator coordinator in _coordinators)
                bootstraps.Add(coordinator.BootstrapAsync(linkedToken));

            await UniTask.WhenAll(bootstraps);
        }

        public void Dispose()
        {
            if (_wasActivated == false || _isDeactivated)
                return;

            _isDeactivated = true;

            _scopeCancellation.Cancel();
            _scopeCancellation.Dispose();
            _scopeCancellation = null;

            // На выходе из приложения Unity сносит объекты в произвольном порядке: трогать вью уже нельзя
            if (Application.exitCancellationToken.IsCancellationRequested)
                return;

            foreach (TViewCoordinator coordinator in _coordinators)
                coordinator.OnDeactivated();
        }
    }
}