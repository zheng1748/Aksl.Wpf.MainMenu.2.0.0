using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

using Prism;
using Prism.Commands;
using Prism.Events;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Unity;
using Unity;

using Aksl.Toolkit.Controls;

using Aksl.Infrastructure;

namespace Aksl.Modules.ExpandHamburgerMenuTreeBar.ViewModels
{
    public class TreeBarItemViewModel : Mvvm.NodeViewModel
    {
        #region Members
        protected readonly IEventAggregator _eventAggregator;
        private readonly MenuItem _menuItem;
        #endregion

        #region Constructors
        public TreeBarItemViewModel() : base()
        {
            _menuItem = null;
        }

        public TreeBarItemViewModel(MenuItem menuItem) : base(menuItem.Name, menuItem.Title, null)
        {
            _menuItem = menuItem;

            _eventAggregator = PrismUnityExtensions.GetEventAggregator();
        }

        public TreeBarItemViewModel(MenuItem menuItem, TreeBarItemViewModel parent) : base(menuItem.Name, menuItem.Title, parent)
        {
            _menuItem = menuItem;

            _eventAggregator = PrismUnityExtensions.GetEventAggregator();
        }

        //public TreeBarItemViewModel(IEventAggregator eventAggregator, MenuItem menuItem) : this(eventAggregator, menuItem, null)
        //{
        //}

        //public TreeBarItemViewModel(IEventAggregator eventAggregator, MenuItem menuItem, TreeBarItemViewModel parent)
        //{
        //    _eventAggregator = eventAggregator;
        //    _parent = parent;
        //    _menuItem = menuItem;

        //    _children = new((from child in _menuItem.SubMenus
        //                     select new TreeBarItemViewModel(eventAggregator, child, this)).ToList<TreeBarItemViewModel>());
        //}
        #endregion

        #region Properties
        public MenuItem MenuItem => _menuItem;
        public string ActiveContentName { get; set; }
        public bool IsNavigationToRightContent =>
                        IsLeaf && _menuItem.HasNextSubMenu() && _menuItem.HasViewName() && _menuItem.IsNexApplication;
        public bool IsAddViewToRightContent =>
                        IsLeaf && !_menuItem.HasNextSubMenu() && _menuItem.HasViewName() && !_menuItem.IsNexApplication;

        public bool IsSelected
        {
            get => field;
            set
            {
                if (SetProperty<bool>(ref field, value))
                {
                    int level = Level;
                    if (field)
                    {
                        if (field && IsAddViewToRightContent)
                        {
                            AddViewToRightContent();
                        }

                        if (field && IsNavigationToRightContent)
                        {
                            NavigationToRightContent();
                        }
                    }
                }
            }
        }

        public bool IsExpanded
        {
            get => field;
            set
            {
                SetProperty<bool>(ref field, value);

                if (field && Parent is not null)
                {
                    if (!(Parent as TreeBarItemViewModel).IsExpanded)
                    {
                        (Parent as TreeBarItemViewModel).IsExpanded = true;
                    }
                }
            }
        } = false;

        public PackIconKind IconKind =>
              _menuItem.IconKind.ToPackIconKind();
        //public PackIconKind IconKind
        //{
        //    get
        //    {
        //        PackIconKind kind = PackIconKind.None;

        //        _ = Enum.TryParse(_menuItem.IconKind, out kind);

        //        return kind;
        //    }
        //}

        public bool IsEnabled
        {
            get => field;
            set
            {
                if (SetProperty<bool>(ref field, value))
                {
                    foreach (var children in this.Children)
                    {
                        (children as TreeBarItemViewModel).IsEnabled = field;
                    }
                }
            }
        } = true;
        #endregion

        #region Add View To RightContent Method
        public void AddViewToRightContent()
        {
            var dialogViewService = PrismUnityExtensions.GetDialogViewService();

            ActiveContentManagerExtensions.AddViewToRandomContentAsync(_menuItem, this.ActiveContentName).Await(completedCallback: null, configureAwait: false, errorCallback: (ex) =>
            {
                System.Windows.Application.Current?.Dispatcher.Invoke(async () =>
                {
                    await dialogViewService.AlertAsync(message: $"{ex.Message} \".", title: $"Error:Add View");
                });
            });
        }
        #endregion

        #region Navigation To RightContent Method
        public void NavigationToRightContent()
        {
            var dialogViewService = PrismUnityExtensions.GetDialogViewService();

            ActiveContentManagerExtensions.NavigationToRandomContentAsync(_menuItem, this.ActiveContentName, new() { { "CurrentMenuItem", _menuItem } }).Await(completedCallback: null, configureAwait: false, errorCallback: (ex) =>
            {
                System.Windows.Application.Current?.Dispatcher.Invoke(async () =>
                {
                    await dialogViewService.AlertAsync(message: $"{ex.Message} \".", title: $"Error:Add View To RightContent");
                });
            });
        }
        #endregion
    }
}