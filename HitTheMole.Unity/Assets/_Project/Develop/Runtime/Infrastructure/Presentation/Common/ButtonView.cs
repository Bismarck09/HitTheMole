using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Common
{
    public class ButtonView : ViewBase
    {
        public event Action Pressed;

        [SerializeField] private Button _button;
        
        public void SetInteractable(bool interactable) => _button.interactable = interactable;
        
        private void Awake() => _button.onClick.AddListener(OnButtonClicked);
        
        private void OnButtonClicked() => Pressed?.Invoke();
    }
}