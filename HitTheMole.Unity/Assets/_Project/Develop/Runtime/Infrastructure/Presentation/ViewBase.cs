using UnityEngine;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation
{
    public abstract class ViewBase : MonoBehaviour, IView
    {
        public virtual void Show() => gameObject.SetActive(true);
        public virtual void Hide() => gameObject.SetActive(false);
    }
}