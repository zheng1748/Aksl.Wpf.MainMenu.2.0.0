using Unity;

using Prism.Ioc;
using Prism.Modularity;
using Prism.Mvvm;

using Aksl.Modules.MenuSideBar.ViewModels;
using Aksl.Modules.MenuSideBar.Views;

namespace Aksl.Modules.MenuSideBar 
{
    public class MenuSideBarModule : IModule
    {
        #region Members
        private readonly IUnityContainer _container;
        #endregion

        #region Constructors
        public MenuSideBarModule(IUnityContainer container)
        {
            this._container = container;
        }
        #endregion

        #region IModule
        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<MenuSideBarHubView>();

           // containerRegistry.RegisterForNavigation<RadarsManagerMenuSubHubView>();
        }

        public void OnInitialized(IContainerProvider containerProvider)
        {
            ViewModelLocationProvider.Register(typeof(MenuSideBarHubView).ToString(),
                                                () => this._container.Resolve<MenuSideBarHubViewModel>());

            //ViewModelLocationProvider.Register(typeof(RadarsManagerMenuSubHubView).ToString(),
            //                                     () => this._container.Resolve<RadarsManagerMenuSubHubViewModel>());
        }
        #endregion
    }
}
