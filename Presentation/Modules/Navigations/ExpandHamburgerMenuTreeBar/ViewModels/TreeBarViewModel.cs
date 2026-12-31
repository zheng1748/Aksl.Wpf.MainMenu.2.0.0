using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

using Prism.Events;
using Prism.Mvvm;

using Aksl.Infrastructure;

namespace Aksl.Modules.ExpandHamburgerMenuTreeBar.ViewModels
{
    public class TreeBarViewModel : BindableBase
    {
        #region Members
        private readonly IEventAggregator _eventAggregator;
        private readonly IMenuService _menuService;
        private MenuItem _rootMenuItem;
        private MenuItem _parentMenuItem;
        #endregion

        #region Constructors
        public TreeBarViewModel()
        {
            _eventAggregator = PrismUnityExtensions.GetEventAggregator();

            TopTreeBarItems = new();
        }

        //public TreeBarViewModel(IEventAggregator eventAggregator, IMenuService menuService, MenuItem rootMenuItem)
        //{
        //    _eventAggregator = eventAggregator;
        //    _menuService = menuService;

        //    _rootMenuItem = rootMenuItem;

        //    TopTreeBarItems = new();
        //}
        #endregion

        #region Properties
        public ObservableCollection<TreeBarItemViewModel> TopTreeBarItems { get; set; }
       // public ObservableCollection<TreeBarItemViewModel> TreeBarItems { get; }

       // public ObservableCollection<TreeBarItemViewModel> AllTreeBarItems { get; }
        public TreeBarItemViewModel SelectedTreeSideBarItem
        {
            get => field;
            set => SetProperty(ref field, value);
        }

        //public bool IsLoading
        //{
        //    get => field;
        //    set => SetProperty<bool>(ref field, value);
        //} = false;
        #endregion

        #region SetActiveContentNameAndPropertyChanged Method
        public void SetActiveContentNameAndPropertyChanged(string activeContentName)
        {
            foreach (var tbi in TopTreeBarItems)
            {
                int level = 1;
                tbi.Level = level;
                RecursiveSubMenuItem(tbi, level);
            }

            void RecursiveSubMenuItem(TreeBarItemViewModel treeBarItemViewModel, int level)
            {
                AddPropertyChanged(treeBarItemViewModel);

                if (treeBarItemViewModel.IsLeaf)
                {
                    treeBarItemViewModel.ActiveContentName = activeContentName;
                }

                if (treeBarItemViewModel.HasChildren)
                {
                    level++;
                    foreach (var smi in treeBarItemViewModel.Children)
                    {
                        smi.Level = level;
                    }

                    foreach (var smi in treeBarItemViewModel.Children)
                    {
                        RecursiveSubMenuItem(smi as TreeBarItemViewModel, level);
                    }
                }
            }
        }

        private void AddPropertyChanged(TreeBarItemViewModel treeBarItemViewModel)
        {
            treeBarItemViewModel.PropertyChanged += (sender, e) =>
            {
                if (sender is TreeBarItemViewModel tsbivm)
                {
                    if (e.PropertyName == nameof(TreeBarItemViewModel.IsSelected))
                    {
                        if (SelectedTreeSideBarItem is null &&
                                   (tsbivm is not null && tsbivm.IsSelected && tsbivm != SelectedTreeSideBarItem))
                        {
                            SelectedTreeSideBarItem = tsbivm;
                        }

                        if (SelectedTreeSideBarItem is not null &&
                                  (tsbivm is not null && tsbivm.IsSelected && tsbivm != SelectedTreeSideBarItem))
                        {
                            //SelectedTreeSideBarItem.IsSelected = false;

                            SelectedTreeSideBarItem = tsbivm;
                        }
                    }
                }
            };
        }
        #endregion

        #region Create TreeBarItem ViewModels Method
        //internal async Task CreateTreeBarItemViewModelsAsync()
        //{
        //    IsLoading = true;

        //    var parentMenuItem = await _menuService.GetMenuAsync(_rootMenuItem.NavigationName);
        //    _parentMenuItem = parentMenuItem;
        //    var subMenuItems = _parentMenuItem.SubMenus;
        //    NodeResolver<TreeBarItemViewModel> nodeResolver = new();

        //    foreach (var smi in subMenuItems)
        //    {
        //        TreeBarItemViewModel virtualParent = new();
        //        Func<MenuItem, TreeBarItemViewModel, TreeBarItemViewModel> childResolver = ((m, p) => { return new TreeBarItemViewModel(m, p); });
        //        var topItem = await nodeResolver.GetTopItemByMenuItemAsync(smi, virtualParent, childResolver, false);
        //        TopTreeBarItems.Add(topItem);
        //    }

        //    SetActiveContentNameAndPropertyChanged();

        //    void SetActiveContentNameAndPropertyChanged()
        //    {
        //        foreach (var tbi in TopTreeBarItems)
        //        {
        //            int level = 1;
        //            tbi.Level = level;
        //            RecursiveSubMenuItem(tbi, level);
        //        }

        //        void RecursiveSubMenuItem(TreeBarItemViewModel treeBarItemViewModel, int level)
        //        {
        //            AddPropertyChanged(treeBarItemViewModel);

        //            if (treeBarItemViewModel.IsLeaf)
        //            {
        //                treeBarItemViewModel.ActiveContentName = _rootMenuItem.ActiveContentName;
        //            }

        //            if (treeBarItemViewModel.HasChildren)
        //            {
        //                level++;
        //                foreach (var smi in treeBarItemViewModel.Children)
        //                {
        //                    smi.Level = level;
        //                }

        //                foreach (var smi in treeBarItemViewModel.Children)
        //                {
        //                    RecursiveSubMenuItem(smi as TreeBarItemViewModel, level);
        //                }
        //            }
        //        }

        //        void AddPropertyChanged(TreeBarItemViewModel treeBarItemViewModel)
        //        {
        //            treeBarItemViewModel.PropertyChanged += (sender, e) =>
        //            {
        //                if (sender is TreeBarItemViewModel tsbivm)
        //                {
        //                    if (e.PropertyName == nameof(TreeBarItemViewModel.IsSelected))
        //                    {
        //                        if (SelectedTreeSideBarItem is null &&
        //                                   (tsbivm is not null && tsbivm.IsSelected && tsbivm != SelectedTreeSideBarItem))
        //                        {
        //                            SelectedTreeSideBarItem = tsbivm;
        //                        }

        //                        if (SelectedTreeSideBarItem is not null &&
        //                                  (tsbivm is not null && tsbivm.IsSelected && tsbivm != SelectedTreeSideBarItem))
        //                        {
        //                            //SelectedTreeSideBarItem.IsSelected = false;

        //                            SelectedTreeSideBarItem = tsbivm;
        //                        }
        //                    }
        //                }
        //            };
        //        }

        //        IsLoading = false;
        //    }
        //}
        #endregion
    }
}
