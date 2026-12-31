using Aksl.ActiveContents.ViewModels;
using Aksl.Infrastructure;
using Aksl.Modules.Account.Views;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Unity;
using Unity;

namespace Aksl.Modules.Shell
{
    public class ShellModule : IModule
    {
        #region Members
        private readonly IUnityContainer _container;
        #endregion

        #region Constructors
        public ShellModule(IUnityContainer container)
        {
            _container = container;
        }
        #endregion

        #region IModule
        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            // _container.RegisterSingleton(from: typeof(RandomActiveContentViewModel), to: typeof(RandomActiveContentViewModel), name: ActiveContentNames.ShellContent);
        }

        public void OnInitialized(IContainerProvider containerProvider)
        {
            var shellActiveContentViewModel = containerProvider.Resolve<RandomActiveContentViewModel>(name: ActiveContentNames.ShellContent);
            var mainMenuActiveContentViewModel = containerProvider.Resolve<RandomActiveContentViewModel>(name: ActiveContentNames.MainMenuContent);

            ActiveContentManager.Instance.RegisterNavigationForRandomContentt(name: "MainMenuHubView",
                                                                              title: "MainMenuHubView",
                                                                              viewTypeAssemblyQualifiedName: "Aksl.Modules.MainMenu.Views.MainMenuHubView,Aksl.Modules.MainMenu",
                                                                              randomActiveContentViewModel: mainMenuActiveContentViewModel,
                                                                              navigationParameters: new() { { "ActiveContentName", ActiveContentNames.ShellContent } },
                                                                              isActive: false);
        }
        #endregion
    }
}
