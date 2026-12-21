using System.Threading;
using Cysharp.Threading.Tasks;
using PrimeTween;

namespace _Project.Develop.Runtime.Utils.Extensions
{
    public static class PrimeTweenExtensions
    {
        public static async UniTask ToUniTask(this Sequence sequence, bool completeOnCancel = false, CancellationToken cancellationToken = default)
        {
            while (sequence.isAlive)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    StopOrComplete(sequence, completeOnCancel);
                    cancellationToken.ThrowIfCancellationRequested();
                }

                await UniTask.Yield();
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        public static async UniTask ToUniTask(this Tween tween, bool completeOnCancel = false, CancellationToken cancellationToken = default)
        {
            while (tween.isAlive)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    StopOrComplete(tween, completeOnCancel);
                    cancellationToken.ThrowIfCancellationRequested();
                }

                await UniTask.Yield();
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        private static void StopOrComplete(Sequence sequence, bool completeOnCancel)
        {
            if (sequence.isAlive == false)
                return;

            if (completeOnCancel)
                sequence.Complete();
            else
                sequence.Stop();
        }

        private static void StopOrComplete(Tween tween, bool completeOnCancel)
        {
            if (tween.isAlive == false)
                return;

            if (completeOnCancel)
                tween.Complete();
            else
                tween.Stop();
        }
    }
}
