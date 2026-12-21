using System;
using System.Threading;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using _Project.Develop.Runtime.Utils.Extensions;
using Cysharp.Threading.Tasks;
using PrimeTween;

namespace _Project.Develop.Runtime.Presentation.MainMenu.LevelSelection
{
    public sealed class LevelPresenter : Presenter<LevelView, LevelPresenterParams>
    {
        private Sequence _currentAnimation;

        public LevelPresenter(IViewFactory viewFactory)
            : base(viewFactory)
        {
        }

        public event Action<int> Pressed;

        public void SetInteractable(bool isInteractable) =>
            View.Button.SetInteractable(isInteractable && Params.IsLocked == false);

        protected override UniTask InitializeInternalAsync(CancellationToken cancellationToken)
        {
            View.SetNumber(Params.LevelNumber.ToString());
            View.SetPassed(Params.IsPassed);
            View.SetLocked(Params.IsLocked);

            View.Button.Pressed += OnPressed;

            return UniTask.CompletedTask;
        }

        protected override async UniTask ShowInternalAsync(CancellationToken cancellationToken)
        {
            SetInteractable(true);

            _currentAnimation = View.BuildShowAnimation();
            await _currentAnimation.ToUniTask(completeOnCancel: true, cancellationToken: cancellationToken);
        }

        protected override void DisposeInternal()
        {
            View.Button.Pressed -= OnPressed;

            if (_currentAnimation.isAlive)
                _currentAnimation.Complete();
        }

        private void OnPressed() => Pressed?.Invoke(Params.LevelNumber);
    }
}
