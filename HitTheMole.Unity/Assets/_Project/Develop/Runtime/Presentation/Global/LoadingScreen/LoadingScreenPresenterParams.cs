using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.LoadingScreen;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Global.LoadingScreen
{
    public class LoadingScreenPresenterParams : IPresenterParams
    {
        public readonly LoadingScreenModel Model;

        public LoadingScreenPresenterParams(LoadingScreenModel model)
        {
            Model = model;
        }
    }
}