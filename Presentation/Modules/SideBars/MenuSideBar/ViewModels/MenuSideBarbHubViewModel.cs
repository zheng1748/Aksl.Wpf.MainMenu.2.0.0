using Aksl.ActiveContents.ViewModels;
using Aksl.Dialogs.Services;
using Aksl.Infrastructure;
using Aksl.Infrastructure.Events;
using Aksl.Modules.MenuSideBar.Views;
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
using System.Windows.Documents;
using System.Windows.Media;
using Unity;

namespace Aksl.Modules.MenuSideBar.ViewModels
{
    public class MenuSideBarHubViewModel : HamburgerMenuViewModel, INavigationAware
    {
        #region Members
        private readonly IUnityContainer _container;
        private readonly IEventAggregator _eventAggregator;
        private readonly IDialogViewService _dialogViewService;
        private readonly IMenuService _menuService;
        //private string _workspaceViewEventName;
        #endregion

        #region Constructors
        public MenuSideBarHubViewModel()
        {
            _container = PrismIocExtensions.GetUnityContainer();
            _eventAggregator = PrismUnityExtensions.GetEventAggregator();
            _dialogViewService = PrismUnityExtensions.GetDialogViewService();
            _menuService = PrismUnityExtensions.GetMenuService();

            SelectedDisplayMode = SplitViewDisplayMode.CompactInline;
            SelectedPlacement = SplitViewPanePlacement.Left;
            IsPaneOpen = true;

            ActiveContentName = $"RightContent.{nameof(MenuSideBarHubViewModel)}";
            RegisterActiveContent();
            RegisterHamburgerMenuBarPaneOpenEvent();

            CreateHierarchicalMenusViewModel().Await();
        }
        #endregion

        #region Properties
        public string ActiveContentName { get; set; }
        public RandomActiveContentViewModel RightContentActiveContentViewModel
        {
            get;
            set => SetProperty<RandomActiveContentViewModel>(ref field, value);
        }
        public HierarchicalMenusViewModel HierarchicalMenus { get; private set; }

        public bool IsLoading
        {
            get => field;
            set => SetProperty<bool>(ref field, value);
        } = false;
        #endregion

        #region Register HamburgerMenuBarPaneOpen Event
        private void RegisterHamburgerMenuBarPaneOpenEvent()
        {
            _eventAggregator.GetEvent<OnHamburgerMenuBarPaneOpenEvent>().Subscribe(async (hmbpoe) =>
            {
                try
                {
                    IsPaneOpen = hmbpoe.IsPaneOpen;
                }
                catch (Exception ex)
                {
                    await _dialogViewService.AlertAsync(message: $"Subscribe PaneOpen Event Error.: \"{ex.Message}\"", title: "Error");
                }
            }, ThreadOption.UIThread, true);
        }
        #endregion

        #region Get HamburgerMenu State Method
        private bool IsCompact
        {
            get
            {
                return SelectedDisplayMode switch
                {
                    SplitViewDisplayMode.CompactInline or SplitViewDisplayMode.CompactOverlay => true,
                    _ => false,
                };
            }
        }

        private bool IsInline
        {
            get
            {
                return SelectedDisplayMode switch
                {
                    SplitViewDisplayMode.CompactInline or SplitViewDisplayMode.Inline => true,
                    _ => false
                };
            }
        }

        protected virtual string GetVisualState()
        {
            string state;

            if (IsPaneOpen)
            {
                state = "Open";
                state += IsInline ? "Inline" : SelectedDisplayMode.ToString();
            }
            else
            {
                state = "Closed";
                if (IsCompact)
                {
                    state += "Compact";
                }
                //else
                //{
                //    return state;
                //}
            }

            state += SelectedPlacement.ToString();

            return state;
        }
        #endregion

        #region Register ActiveContent Method
        private void RegisterActiveContent()
        {
            _container.RegisterSingleton(from: typeof(RandomActiveContentViewModel), to: typeof(RandomActiveContentViewModel), name: this.ActiveContentName);
            var rightContentActiveContentViewModel = _container.Resolve<RandomActiveContentViewModel>(name: this.ActiveContentName);

            RightContentActiveContentViewModel = rightContentActiveContentViewModel;
        }
        #endregion

        #region Create HierarchicalMenus ViewModel Method
        private async Task CreateHierarchicalMenusViewModel()
        {
            try
            {
                IsLoading = true;

                var rootMenuItem = await _menuService.GetMenuAsync("All");
                var subMenuItems = rootMenuItem.SubMenus;
                NodeResolver<HierarchicalMenuItemViewModel> nodeResolver = new();
                List<HierarchicalMenuItemViewModel> topHierarchicalMenuItems = new();

                foreach (var smi in subMenuItems)
                {
                    HierarchicalMenuItemViewModel virtualParent = new();
                    Func<Aksl.Infrastructure.MenuItem, HierarchicalMenuItemViewModel, HierarchicalMenuItemViewModel> childResolver = ((m, p) => { return new HierarchicalMenuItemViewModel(m, p); });
                    var topItem = await nodeResolver.GetTopItemByMenuItemAsync(smi, virtualParent, childResolver, false);
                    topHierarchicalMenuItems.Add(topItem);
                }

                HierarchicalMenus = new()
                {
                    TopHierarchicalMenuItems = new(topHierarchicalMenuItems)
                };
             
                HierarchicalMenus.SetPropertyChanged();
                HierarchicalMenus.SetActiveContentName(this.ActiveContentName);
                RaisePropertyChanged(nameof(HierarchicalMenus));
            }
            catch(Exception ex)
            {
                await _dialogViewService.AlertAsync(message: $"{ex.Message} \".", title: $"Create Hierarchical Menus");
            }
            finally 
            {
                IsLoading = false;
            }
        }
        #endregion

        #region INavigationAware
        public void OnNavigatedTo(NavigationContext navigationContext)
        {
            var parameters = navigationContext.Parameters;
            if (parameters is not null)
            {
                if (parameters.TryGetValue("ActiveContentName", out string activeContentName))
                {
                    ActiveContentName = activeContentName;
                }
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
