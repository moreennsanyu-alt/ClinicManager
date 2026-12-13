using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;

namespace ClinicManager.Win;

public partial class App : CMApplication
{
    protected override Window CreateShell()
    {
        return Container.Resolve<ShellWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterForNavigation<MainView>();
    }
}
