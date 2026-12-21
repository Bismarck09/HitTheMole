using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Common
{
    public class ResourceView : ViewBase
    {
        [SerializeField] private Image _icon;
        [SerializeField] private CountView _count;

        public void SetIcon(Sprite icon)
        {
            _icon.sprite = icon;
            _icon.enabled = icon != null;
        }
        
        public void SetAmount(int value) => _count.SetValue(value);
        public void SetAmountAnimated(int value) => _count.SetValueAnimated(value);
    }
}