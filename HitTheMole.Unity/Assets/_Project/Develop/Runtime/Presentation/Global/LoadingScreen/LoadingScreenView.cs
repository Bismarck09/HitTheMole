using _Project.Develop.Runtime.Infrastructure.Presentation.Common;
using PrimeTween;
using UnityEngine;
using TMPro;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Global.LoadingScreen
{
    public class LoadingScreenView : ViewBase
    {
        private const float FADE_DURATION = 0.25f;
        private const float PROGRESS_SPEED = 2f;

        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private FillerView _filler;

        private float _targetProgress01;
        private float _shownProgress01;

        public bool IsProgressSettled => Mathf.Approximately(_shownProgress01, _targetProgress01);

        public override void Show()
        {
            base.Show();
            _canvasGroup.alpha = 1f;
        }

        public void SetDescription(string description) => _description.text = description;

        public void SetProgress(float progress01)
        {
            _targetProgress01 = Mathf.Clamp01(progress01);

            if (_targetProgress01 < _shownProgress01)
                ApplyProgress(_targetProgress01);
        }

        public Sequence BuildHideAnimation()
            => Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Alpha(
                    target: _canvasGroup,
                    startValue: 1f,
                    endValue: 0f,
                    duration: FADE_DURATION,
                    useUnscaledTime: true));

        private void Update()
        {
            if (IsProgressSettled)
                return;

            ApplyProgress(Mathf.MoveTowards(
                _shownProgress01, _targetProgress01, PROGRESS_SPEED * Time.unscaledDeltaTime));
        }

        private void ApplyProgress(float value01)
        {
            _shownProgress01 = value01;
            _filler.SetInstant(value01);
        }
    }
}