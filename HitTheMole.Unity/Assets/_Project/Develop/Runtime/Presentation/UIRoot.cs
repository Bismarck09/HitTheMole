using UnityEngine;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation
{
    public class UIRoot : MonoBehaviour
    {
        [SerializeField] private Transform _worldTrackedLayer;
        [SerializeField] private Transform _hudLayer;
        [SerializeField] private Transform _popupLayer;
        [SerializeField] private Transform _loadingScreenLayer;
        [SerializeField] private Transform _errorPopupLayer;
        [SerializeField] private GameObject _loadingBackdrop;
        

        public Transform WorldTrackedLayer => _worldTrackedLayer;
        public Transform HudLayer => _hudLayer;
        public Transform PopupLayer => _popupLayer;
        public Transform LoadingScreenLayer => _loadingScreenLayer;
        public Transform ErrorPopupLayer => _errorPopupLayer;
        public GameObject LoadingBackdrop => _loadingBackdrop;
    }
}