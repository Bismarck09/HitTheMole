using System.Collections.Generic;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using Cysharp.Threading.Tasks;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope
{
    public abstract class ViewCoordinatorBase
    {
        private readonly List<Presenter> _children = new List<Presenter>();

        protected CancellationToken ScopeCancellation { get; private set; }

        public virtual void OnActivated(CancellationToken scopeCancellation)
            => ScopeCancellation = scopeCancellation;

        public virtual UniTask BootstrapAsync(CancellationToken cancellationToken)
            => UniTask.CompletedTask;

        public virtual void OnDeactivated()
        {
            foreach (Presenter child in new List<Presenter>(_children))
                child.Dispose();

            foreach (Presenter child in _children)
                child.DisposingStarted -= OnChildDisposingStarted;

            _children.Clear();
            ScopeCancellation = default;
        }

        protected void AttachChild(Presenter presenter)
        {
            _children.Add(presenter);
            presenter.DisposingStarted += OnChildDisposingStarted;
        }

        private void OnChildDisposingStarted(Presenter presenter)
        {
            presenter.DisposingStarted -= OnChildDisposingStarted;
            _children.Remove(presenter);
        }
    }
}