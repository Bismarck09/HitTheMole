using System.Collections.Generic;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.MainMenu
{
    public class MainMenuUIScopeService : ViewScopeService<IMainMenuUICoordinator>
    {
        public MainMenuUIScopeService(IEnumerable<IMainMenuUICoordinator> coordinators) : base(coordinators)
        {
        }
    }
}