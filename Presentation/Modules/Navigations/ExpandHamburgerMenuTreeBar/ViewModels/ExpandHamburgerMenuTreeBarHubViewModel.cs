using Aksl.ActiveContents.ViewModels;
using Aksl.Dialogs.Services;
using Aksl.Infrastructure;
using Aksl.Infrastructure.Events;
using Aksl.Mvvm;
using Prism;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Unity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Unity;

namespace Aksl.Modules.ExpandHamburgerMenuTreeBar.ViewModels
{
    public class ExpandHamburgerMenuTreeBarHubViewModel : HamburgerMenuViewModel, INavigationAware
    {
        #region Members
        private readonly IUnityContainer _container;
        private readonly IEventAggregator _eventAggregator;
        private readonly IRegionManager _regionManager;
        private readonly IDialogViewService _dialogViewService;
        private readonly IMenuService _menuService;
        private object _currentView;
        private string _workspaceViewEventName;
        #endregion

        #region Constructors
        public ExpandHamburgerMenuTreeBarHubViewModel()
        {
            _container = PrismIocExtensions.GetUnityContainer();
            _eventAggregator = _container.Resolve<IEventAggregator>();
            _dialogViewService = _container.Resolve<IDialogViewService>();
            _menuService = _container.Resolve<IMenuService>();

            SelectedDisplayMode = (Mvvm.SplitViewDisplayMode)SplitViewDisplayMode.CompactInline;
            IsPaneOpen = true;
            SelectedPlacement = (Mvvm.SplitViewPanePlacement)SplitViewPanePlacement.Left;
        }
        #endregion

        #region Properties
        public string ActiveContentName { get; set; }
        public RandomActiveContentViewModel RightContentActiveContentViewModel { get; set; }
        public TreeBarViewModel TreeBar { get; private set; }

        public string ExpanderHeaderTitle
        {
            get => field;
            set => SetProperty<string>(ref field, value);
        }

        public bool IsLoading
        {
            get => field;
            set => SetProperty<bool>(ref field, value);
        } = false;
        #endregion

        #region Register ActiveContents Method
        private void RegisterActiveContent()
        {
            _container.RegisterSingleton(from: typeof(RandomActiveContentViewModel), to: typeof(RandomActiveContentViewModel), name: this.ActiveContentName);
            var rightContentActiveContentViewModel = PrismIocExtensions.GetUnityContainer().Resolve<RandomActiveContentViewModel>(name: this.ActiveContentName);

            RightContentActiveContentViewModel = rightContentActiveContentViewModel;
            RaisePropertyChanged(nameof(RightContentActiveContentViewModel));
        }
        #endregion

        #region Create TreeBar ViewModel Method
        private async Task CreateTreeBarViewModelAsync(MenuItem currentMenuItem)
        {
            IsLoading = true;

            try
            {
               var rootMenuItem = await _menuService.GetMenuAsync(currentMenuItem.NavigationName);
                var subMenuItems = rootMenuItem.SubMenus;
                NodeResolver<TreeBarItemViewModel> nodeResolver = new();
                List<TreeBarItemViewModel> topTreeBarItems = new();

                TreeBar = new();

                foreach (var smi in subMenuItems)
                {
                    TreeBarItemViewModel virtualParent = new();
                    Func<MenuItem, TreeBarItemViewModel, TreeBarItemViewModel> childResolver = ((m, p) => { return new TreeBarItemViewModel(m, p); });
                    var topItem = await nodeResolver.GetTopItemByMenuItemAsync(smi, virtualParent, childResolver, false);
                    TreeBar.TopTreeBarItems.Add(topItem);
                }

                TreeBar.SetActiveContentNameAndPropertyChanged(this.ActiveContentName);
                RaisePropertyChanged(nameof(TreeBar));
            }
            catch (Exception ex)
            {
                await _dialogViewService.AlertAsync(message: $"Unable to create tree bar : \"{ex.Message}\"", title: "Error: Create TreeBar");
            }
            finally
            {
                if (IsLoading)
                {
                    IsLoading = false;
                }
            }
        }
        #endregion

        #region INavigationAware
        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            var parameters = navigationContext.Parameters;
            if (parameters.TryGetValue("CurrentMenuItem", out MenuItem currentMenuItem))
            {
                ActiveContentName = currentMenuItem.ActiveContentName;
                ExpanderHeaderTitle = currentMenuItem.NavigationName;
                RegisterActiveContent();

                CreateTreeBarViewModelAsync(currentMenuItem).Await();
            }
        }

        public bool IsNavigationTarget(NavigationContext navigationContext)
        {
            return true;
        }

        public void OnNavigatedFrom(NavigationContext navigationContext)
        {

        }
        #endregion
    }
}
