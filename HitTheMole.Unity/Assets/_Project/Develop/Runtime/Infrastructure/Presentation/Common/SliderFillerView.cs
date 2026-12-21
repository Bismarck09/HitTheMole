using _Project.Develop.Runtime.Infrastructure.Presentation.Common;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Common
{
    public class SliderFillerView : FillerView
    {
        [SerializeField] private Slider _slider;

        protected override void SetInstantInternal(float value01) => _slider.value = value01;
    }
}