using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Prism.Regions;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Container = DryIoc.Container;
using System.Runtime;
using Prism.Modularity;

namespace ClinicManager.Win;

public abstract class CMApplication : PrismApplication
{
        /// <summary>
    /// Prism's DryIoc container with the Microsoft.Extensions.DependencyInjection adapter,
    /// so anything registered on an IServiceCollection (HttpClientFactory, logging, options...) is resolvable by Prism too.
    /// </summary>
    protected override IContainerExtension CreateContainerExtension()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);

        var container = new Container(CreateContainerRules())
            .WithDependencyInjectionAdapter(services);

        return new DryIocContainerExtension(container);
    }

    public abstract void ConfigureServices(IServiceCollection services);
    
    protected override Rules CreateContainerRules()
    {
        return Rules.Default.WithConcreteTypeDynamicRegistrations(reuse: Reuse.Transient)
                        .With(Made.Of(FactoryMethod.ConstructorWithResolvableArguments))
                        .WithFuncAndLazyWithoutRegistration()
                        .WithTrackingDisposableTransients()
                        //.WithoutFastExpressionCompiler()
                        .WithFactorySelector(Rules.SelectLastRegisteredFactory());
    }

    // App.xaml.cs
    protected override void ConfigureModuleCatalog(IModuleCatalog catalog)
    {
        var moduleTypes = typeof(App).Assembly
            .GetTypes()
            .Where(t => typeof(IModule).IsAssignableFrom(t)
                    && t is { IsAbstract: false, IsInterface: false });

        foreach (var type in moduleTypes)
            catalog.AddModule(type);   // WhenAvailable by default
    }
    protected override void ConfigureViewModelLocator()
    {
        ViewModelLocationProvider.SetDefaultViewModelFactory((viewModelType) => 
        {
            return Container.Resolve(viewModelType);
        });
        
        ViewModelLocationProvider.SetDefaultViewTypeToViewModelTypeResolver(viewType =>
        {
            var viewName = viewType.FullName;
            var assemblyName = viewType.Assembly.FullName;
            string viewModelName;

            if (viewName.EndsWith("Window"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Window".Length);
                viewModelName = ResolveFirst(assemblyName, baseName + "ViewModel", baseName + "WindowViewModel");
            }
            else if (viewName.EndsWith("Page"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Page".Length);
                viewModelName = ResolveFirst(assemblyName, baseName + "PageViewModel", baseName + "ViewModel");
            }
            else if (viewName.EndsWith("Control"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Control".Length);
                viewModelName = ResolveFirst(assemblyName, baseName + "ViewModel", baseName + "ControlViewModel");
            }
            else if (viewName.EndsWith("View"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "View".Length);
                viewModelName = baseName + "ViewModel";
            }
            else
            {
                viewModelName = viewName + "ViewModel";
            }

            return Type.GetType($"{viewModelName}, {assemblyName}");
        });
    }

    private static string ResolveFirst(string assemblyName, string primaryName, string fallbackName)
    {
        return Type.GetType($"{primaryName}, {assemblyName}") != null ? primaryName : fallbackName;
    }
}
