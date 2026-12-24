using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation;
using _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Common;
using TMPro;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Common
{
    public class GameplayHUDView : ViewBase
    {
        [SerializeField] private CountView _lives;
        [SerializeField] private CountView _hits;
        [SerializeField] private TMP_Text _hitTarget;
        
        public CountView Lives => _lives;
        public CountView Hits => _hits;
        
        public void SetHitTarget(int target) => _hitTarget.text = $" / {target}";
    }
}