using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Common;
using _Project.Develop.Runtime.Infrastructure.Presentation.Common;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace _Project.Develop.Runtime.Presentation.MainMenu.LevelSelection
{
    public class LevelView : ViewBase
    {
        private const float APPEAR_DURATION = 0.35f;
        private const Ease APPEAR_EASE = Ease.OutBack;

        [SerializeField] private TMP_Text _numberText;
        [SerializeField] private GameObject _passedMark;
        [SerializeField] private GameObject _lockedMark;
        [SerializeField] private RectTransform _body;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private ButtonView _button;

        private Vector3 _homeScale;
        private bool _isHomeScaleCaptured;

        public ButtonView Button => _button;

        public override void Show()
        {
            CaptureHomeScale();

            _canvasGroup.alpha = 1f;
            _canvasGroup.blocksRaycasts = true;
            _body.localScale = _homeScale;
        }

        public override void Hide()
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
        }

        public void SetNumber(string number) => _numberText.text = number;

        public void SetPassed(bool isPassed) => _passedMark.SetActive(isPassed);

        public void SetLocked(bool isLocked) => _lockedMark.SetActive(isLocked);

        public Sequence BuildShowAnimation()
        {
            CaptureHomeScale();

            _body.localScale = Vector3.zero;

            return Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Scale(
                    target: _body,
                    startValue: Vector3.zero,
                    endValue: _homeScale,
                    duration: APPEAR_DURATION,
                    ease: APPEAR_EASE,
                    useUnscaledTime: true));
        }

        private void CaptureHomeScale()
        {
            if (_isHomeScaleCaptured)
                return;

            _isHomeScaleCaptured = true;
            _homeScale = _body.localScale;
        }
    }
}
