using VContainer;

namespace _Project.Develop.Runtime.Presentation.Popups
{
    public static class PopupsInstaller
    {
        public static void InstallPopups(this IContainerBuilder builder)
        {
            builder.Register<PopupService>(Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}
