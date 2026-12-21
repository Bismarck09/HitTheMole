using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using Cysharp.Threading.Tasks;
using PrimeTween;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Global.LoadingScreen
{
    public class LoadingScreenPresenter : Presenter<LoadingScreenView, LoadingScreenPresenterParams>
    {
        private Sequence _currentAnimation;

        public LoadingScreenPresenter(IViewFactory viewFactory)
            : base(viewFactory)
        {
        }

        protected override UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            Params.Model.Changed += OnModelChanged;
            OnModelChanged();
            return UniTask.CompletedTask;
        }

        protected override async UniTask HideInternalAsync(CancellationToken cancellationToken)
        {
            await UniTask.WaitUntil(() => View.IsProgressSettled, cancellationToken: cancellationToken);

            _currentAnimation = View.BuildHideAnimation();
            await _currentAnimation.ToUniTask(cancellationToken: cancellationToken);
        }

        protected override void DisposeInternal()
        {
            Params.Model.Changed -= OnModelChanged;

            if (_currentAnimation.isAlive)
                _currentAnimation.Complete();
        }

        private void OnModelChanged()
        {
            View.SetDescription(Params.Model.Description);
            View.SetProgress(Params.Model.Progress01);
        }
    }
}