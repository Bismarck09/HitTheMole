using System;
using _Project.Develop.Runtime._Project.Develop.Runtime.App.Content;
using _Project.Develop.Runtime.Utils.Reactive;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Gameplay.Features.Level
{
    public class LevelData : IDisposable
    {
        private readonly MoleGameService _moleGameService;
        private readonly ReactiveProperty<int> _points = new();
        private readonly ReactiveProperty<int> _health = new();

        private LevelDefinition _definition;

        public IReadOnlyReactiveProperty<int> Points => _points;
        public IReadOnlyReactiveProperty<int> RemainingHealth => _health;
        public int RequiredPoints => _definition.CountPointsRequiredToWin;
        public int Health => _health.Value;
        public int AccumulatedGold { get; private set; }
        public bool IsFinished { get; private set; }
        public bool IsWon { get; private set; }

        public event Action OnFinished;

        public LevelData(MoleGameService moleGameService)
        {
            _moleGameService = moleGameService;
        }

        public void Initialize(LevelDefinition definition)
        {
            _definition = definition;
            _health.Value = definition.Health;

            _moleGameService.OnMoleHitted += HitMole;
            _moleGameService.OnMoleMissed += MissMole;
        }

        public void Dispose()
        {
            _moleGameService.OnMoleHitted -= HitMole;
            _moleGameService.OnMoleMissed -= MissMole;
        }

        private void HitMole()
        {
            AccumulatedGold += _definition.GoldPerClick;
            _points.Value++;

            if (_points.Value >= RequiredPoints)
                Finish(true);
        }

        private void MissMole()
        {
            _health.Value--;

            if (Health == 0)
            {
                AccumulatedGold = 0;
                Finish(false);
            }
        }

        private void Finish(bool isWon)
        {
            IsWon = isWon;
            IsFinished = true;
            OnFinished?.Invoke();
        }
    }
}