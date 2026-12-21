using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Common;
using TMPro;
using UnityEngine;

namespace _Project.Develop.Runtime.Presentation.GameplayScreen
{
    public sealed class GameplayResultView : ViewBase
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _reward;
        [SerializeField] private ButtonView _menuButton;
        [SerializeField] private ButtonView _retryButton;

        public ButtonView MenuButton => _menuButton;
        public ButtonView RetryButton => _retryButton;

        public void SetResult(bool isWon, int earnedGold)
        {
            _title.text = isWon ? "Победа!" : "Поражение";
            _reward.text = $"Заработано золота: {earnedGold}";
            _reward.gameObject.SetActive(isWon);
            _retryButton.gameObject.SetActive(isWon == false);
        }

        public void SetButtonsInteractable(bool isInteractable)
        {
            _menuButton.SetInteractable(isInteractable);
            _retryButton.SetInteractable(isInteractable);
        }
    }
}