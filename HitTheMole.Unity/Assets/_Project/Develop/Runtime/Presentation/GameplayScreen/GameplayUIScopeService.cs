using System.Collections.Generic;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.GameplayScreen
{
    public class GameplayUIScopeService : ViewScopeService<IGameplayUICoordinator>
    {
        public GameplayUIScopeService(IEnumerable<IGameplayUICoordinator> coordinators) : base(coordinators)
        {
        }
    }
}