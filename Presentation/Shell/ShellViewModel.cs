using Aksl.ActiveContents.ViewModels;
using Aksl.Dialogs.Services;
using Aksl.Infrastructure;
using Aksl.Infrastructure.Events;
using Aksl.Modules.Account.ViewModels;
using Aksl.Modules.Account.Views;
using Microsoft.Win32;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Unity;
using System;
using System.Threading.Tasks;
using Unity;

namespace Aksl.Modules.Shell.ViewModels
{
    public class ShellViewModel : BindableBase
    {
        #region Members
        private readonly IUnityContainer _container;
        private readonly IEventAggregator _eventAggregator;
        private readonly IDialogViewService _dialogViewService;
        #endregion

        #region Constructors
        public ShellViewModel()
        {
            _container = PrismIocExtensions.GetUnityContainer();
            _eventAggregator = _container.Resolve<IEventAggregator>();
            _dialogViewService = _container.Resolve<IDialogViewService>();

            RegisterSignInedEvent();
            RegisterAccessTokenExpiredEvent();

            RegisterActiveContents().Await(configureAwait:true);
        }
        #endregion

        #region Properties
        public RandomActiveContentViewModel ShellActiveContentViewModel
        {
            get;
            set => SetProperty<RandomActiveContentViewModel>(ref field, value);
        }
        public RandomActiveContentViewModel MainMenuActiveContentViewModel
        {
            get;
            set => SetProperty<RandomActiveContentViewModel>(ref field, value);
        }

        public RandomActiveContentViewModel LoginActiveContentViewModel
        {
            get;
            set => SetProperty<RandomActiveContentViewModel>(ref field, value);
        }

        public bool IsPaneOpen
        {
            get;
            set
            {
                if (SetProperty<bool>(ref field, value))
                {
                    _eventAggregator.GetEvent<OnHamburgerMenuBarPaneOpenEvent>().Publish(new() { IsPaneOpen = field });
                }
            }
        }= true;
        #endregion

        #region Register SignIned Event
        private void RegisterSignInedEvent()
        {
            _eventAggregator.GetEvent<OnSignInedEvent>().Subscribe((siet) =>
            {
                if (siet.IsSuccessful)
                {
                    ShellActiveContentViewModel.ClearSelectedItem();

                    MainMenuActiveContentViewModel.SetActiveContentItemByName("MainMenuHubView");
                }
                else
                {
                    //ShellActiveContentViewModel.RetsetContentItemByName("LoginView");
                   // ShellActiveContentViewModel.ClearSelectedItem();
                }
            }, ThreadOption.UIThread, true);
        }
        #endregion

        #region Register AccessTokenExpired Event
        private void RegisterAccessTokenExpiredEvent()
        {
            _eventAggregator.GetEvent<OnAccessTokenExpiredEvent>().Subscribe((atee) =>
            {
                if (atee.IsExpired)
                {
                    ShellActiveContentViewModel.RetsetContentItemByName("LoginView");

                    var loginStatusView = LoginActiveContentViewModel.GetStoreViewElementByName("LoginStatusView") as LoginStatusView;
                    var loginStatusViewModel = loginStatusView.DataContext as LoginStatusViewModel;
                    loginStatusViewModel.IsSignIning = true;
                }
            }, ThreadOption.UIThread, true);
        }
        #endregion

        #region Register ActiveContents Method
        private async Task RegisterActiveContents()
        {
            try
            {
                _container.RegisterSingleton(from: typeof(RandomActiveContentViewModel), to: typeof(RandomActiveContentViewModel), name: ActiveContentNames.ShellContent);
                ShellActiveContentViewModel = PrismIocExtensions.GetUnityContainer().Resolve<RandomActiveContentViewModel>(name: ActiveContentNames.ShellContent);

                RegisterShellContentActiveContent();
                void RegisterShellContentActiveContent()
                {
                    ShellActiveContentViewModel.Add(new()
                    {
                        Name = "LoginView",
                        Title = "LoginView",
                        ViewName = "Aksl.Modules.Account.Views.LoginView,Aksl.Modules.Account",
                        //ViewElement = new LoginView(),
                    }, true);
                }


                RegisterMainMenuActiveContent();
                void RegisterMainMenuActiveContent()
                {
                    _container.RegisterSingleton(from: typeof(RandomActiveContentViewModel), to: typeof(RandomActiveContentViewModel), name: ActiveContentNames.MainMenuContent);
                    MainMenuActiveContentViewModel = PrismIocExtensions.GetUnityContainer().Resolve<RandomActiveContentViewModel>(name: ActiveContentNames.MainMenuContent);

                    //MainMenuActiveContentViewModel.Add(new()
                    //{
                    //    Name = "MainMenuHubView",
                    //    Title = "MainMenuHubView",
                    //    ViewName = "Aksl.Modules.MainMenu.Views.MainMenuHubView,Aksl.Modules.MainMenu"
                    //}, false);
                }

                RegisterLoginActiveContent();
                void RegisterLoginActiveContent()
                {
                    _container.RegisterSingleton(from: typeof(RandomActiveContentViewModel), to: typeof(RandomActiveContentViewModel), name: ActiveContentNames.LoginContent);
                    LoginActiveContentViewModel = PrismIocExtensions.GetUnityContainer().Resolve<RandomActiveContentViewModel>(name: ActiveContentNames.LoginContent);
                 
                    LoginActiveContentViewModel.Add(new()
                    {
                        Name = "LoginStatusView",
                        Title = "LoginStatusView",
                        ViewName = "Aksl.Modules.Account.Views.LoginStatusView,Aksl.Modules.Account",
                        // ViewElement = new LoginStatusView(),
                    },true);
                }
            }
            catch (Exception ex)
            {
                await _dialogViewService.AlertAsync(message: $"Registering Message \"{ex.Message}\"", title: "Error:Register ActiveContents");
            }
        }
        #endregion
    }
}
