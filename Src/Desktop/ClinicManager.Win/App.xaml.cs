using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;
using System.Windows;
using ClinicManager.Win.Presentation.Mvvm;
using ClinicManager.Win.ViewModels;
using ClinicManager.Win.Views;
using ClinicManager.Win.Services;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Prism.Regions;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Runtime;

namespace ClinicManager.Win;

public partial class App : CMApplication
{
    public override void ConfigureServices(IServiceCollection services)
    {
    
    }
    
    protected override Window CreateShell()
    {
        return Container.Resolve<ShellWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterForNavigation<MainView>();
    }
}
