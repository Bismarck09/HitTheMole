using System.Collections.Generic;
using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Scope;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation.Global
{
    public class GlobalUIScopeService : ViewScopeService<IGlobalUICoordinator>
    {
        public GlobalUIScopeService(IEnumerable<IGlobalUICoordinator> coordinators) : base(coordinators)
        {
        }
    }
}