using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Common;
using _Project.Develop.Runtime.Presentation.MainMenu.Wallet;
using UnityEngine;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.MainMenu
{
    public class MainMenuScreenView : ViewBase
    {
        [SerializeField] private ButtonView _playButton;
        [SerializeField] private MetaWalletView _wallet;
        
        public ButtonView PlayButton => _playButton;
        public MetaWalletView Wallet => _wallet;
        
        public void SetInteractable(bool interactable) => _playButton.SetInteractable(interactable);
    }
}