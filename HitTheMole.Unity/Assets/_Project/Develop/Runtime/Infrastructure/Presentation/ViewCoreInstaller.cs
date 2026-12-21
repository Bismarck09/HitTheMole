using _Project.Develop.Runtime.Infrastructure._Project.Develop.Runtime.Infrastructure.Presentation.Presenters;
using _Project.Develop.Runtime.Infrastructure.Presentation;
using VContainer;

namespace _Project.Develop.Runtime._Project.Develop.Runtime.Presentation
{
    public static class ViewCoreInstaller
    {
        public static void InstallViewCore(this IContainerBuilder builder, string scopeName)
        {
            builder.Register<ViewFactory>(Lifetime.Singleton).AsImplementedInterfaces().WithParameter(scopeName);
            builder.Register<PresenterFactory>(Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}