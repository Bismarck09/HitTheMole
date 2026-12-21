using System;
using PrimeTween;
using UnityEngine;

namespace _Project.Develop.Runtime.Presentation.Popups
{
    public static class PopupAnimationCreator
    {
        private const float PUNCH_STRENGTH = 0.1f;
        private const float PUNCH_DURATION = 0.25f;
        private const float PUNCH_FREQUENCY = 5f;
        private const float PUNCH_CLOSE_DURATION = 0.15f;
        private const float EXPAND_OPEN_DURATION = 0.2f;
        private const float EXPAND_CLOSE_DURATION = 0.15f;
        private const float ANTICLICKER_FADE_DURATION = 0.2f;

        public static Sequence BuildOpen(Transform animatingObject, PopupAnimationType animationType)
        {
            switch (animationType)
            {
                case PopupAnimationType.None:
                    return Sequence.Create(useUnscaledTime: true);

                case PopupAnimationType.Punch:
                    return Sequence.Create(useUnscaledTime: true)
                        .Group(Tween.PunchScale(
                            target: animatingObject,
                            strength: Vector3.one * PUNCH_STRENGTH,
                            duration: PUNCH_DURATION,
                            frequency: PUNCH_FREQUENCY,
                            useUnscaledTime: true));

                case PopupAnimationType.Expand:
                    animatingObject.localScale = Vector3.zero;

                    return Sequence.Create(useUnscaledTime: true)
                        .Group(Tween.Scale(
                            target: animatingObject,
                            startValue: Vector3.zero,
                            endValue: Vector3.one,
                            duration: EXPAND_OPEN_DURATION,
                            useUnscaledTime: true));

                default:
                    throw new ArgumentOutOfRangeException(nameof(animationType), animationType, null);
            }
        }

        public static Sequence BuildClose(Transform animatingObject, PopupAnimationType animationType)
        {
            switch (animationType)
            {
                case PopupAnimationType.None:
                    return Sequence.Create(useUnscaledTime: true);

                case PopupAnimationType.Punch:
                    return Sequence.Create(useUnscaledTime: true)
                        .Group(Tween.Scale(
                            target: animatingObject,
                            endValue: Vector3.zero,
                            duration: PUNCH_CLOSE_DURATION,
                            ease: Ease.InBack,
                            useUnscaledTime: true));

                case PopupAnimationType.Expand:
                    return Sequence.Create(useUnscaledTime: true)
                        .Group(Tween.Scale(
                            target: animatingObject,
                            startValue: Vector3.one,
                            endValue: Vector3.zero,
                            duration: EXPAND_CLOSE_DURATION,
                            useUnscaledTime: true));

                default:
                    throw new ArgumentOutOfRangeException(nameof(animationType), animationType, null);
            }
        }

        public static Sequence BuildAnticlickerOpen(CanvasGroup anticlicker, AnticlickerAnimationType animationType)
        {
            switch (animationType)
            {
                case AnticlickerAnimationType.Fade:
                    anticlicker.alpha = 0f;

                    return Sequence.Create(useUnscaledTime: true)
                        .Group(Tween.Alpha(
                            target: anticlicker,
                            startValue: 0f,
                            endValue: 1f,
                            duration: ANTICLICKER_FADE_DURATION,
                            useUnscaledTime: true));

                case AnticlickerAnimationType.None:
                    return Sequence.Create(useUnscaledTime: true);

                default:
                    throw new ArgumentOutOfRangeException(nameof(animationType), animationType, null);
            }
        }

        public static Sequence BuildAnticlickerClose(CanvasGroup anticlicker, AnticlickerAnimationType animationType)
        {
            switch (animationType)
            {
                case AnticlickerAnimationType.Fade:
                    return Sequence.Create(useUnscaledTime: true)
                        .Group(Tween.Alpha(
                            target: anticlicker,
                            startValue: 1f,
                            endValue: 0f,
                            duration: ANTICLICKER_FADE_DURATION,
                            useUnscaledTime: true));

                case AnticlickerAnimationType.None:
                    return Sequence.Create(useUnscaledTime: true);

                default:
                    throw new ArgumentOutOfRangeException(nameof(animationType), animationType, null);
            }
        }
    }
}
