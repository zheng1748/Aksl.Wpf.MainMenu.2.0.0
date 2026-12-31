using Unity;

using Prism.Ioc;
using Prism.Modularity;
using Prism.Mvvm;

using Aksl.Modules.MainMenu.ViewModels;
using Aksl.Modules.MainMenu.Views;

namespace Aksl.Modules.MainMenu 
{
    public class MainMenuModule : IModule
    {
        #region Members
        private readonly IUnityContainer _container;
        #endregion

        #region Constructors
        public MainMenuModule(IUnityContainer container)
        {
            this._container = container;
        }
        #endregion

        #region IModule
        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<MainMenuHubView>();

           // containerRegistry.RegisterForNavigation<RadarsManagerMenuSubHubView>();
        }

        public void OnInitialized(IContainerProvider containerProvider)
        {
            ViewModelLocationProvider.Register(typeof(MainMenuHubView).ToString(),
                                                () => this._container.Resolve<MainMenuHubViewModel>());

            //ViewModelLocationProvider.Register(typeof(RadarsManagerMenuSubHubView).ToString(),
            //                                     () => this._container.Resolve<RadarsManagerMenuSubHubViewModel>());
        }
        #endregion
    }
}
