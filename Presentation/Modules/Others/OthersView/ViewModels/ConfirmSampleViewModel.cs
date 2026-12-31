using Aksl.Dialogs.Services;
using Aksl.Infrastructure;
using Aksl.Toolkit.Controls;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Unity;

namespace Aksl.Modules.Others.ViewModels
{
    public class ConfirmSampleViewModel : BindableBase, INavigationAware
    {
        #region Members
        private readonly IUnityContainer _container;
        private readonly IEventAggregator _eventAggregator;
        private readonly IDialogViewService _dialogViewService;
        #endregion

        #region Constructors
        public ConfirmSampleViewModel(IUnityContainer container, IEventAggregator eventAggregator, IDialogViewService dialogViewService)
        {
            _container = container;
            _eventAggregator = eventAggregator;
            _dialogViewService = dialogViewService;

            RegisterPropertyChanged();
            CreateAlertCommand();
            CreateConfirmCommand();

            IsConfirm=false;
        }
        #endregion

        #region Properties
        public bool IsConfirm
        {
            get => field;
            set => SetProperty<bool>(ref field, value);
        } = true;

        public string Title
        {
            get => field;
            set => SetProperty(ref field, value);
        } = "Notification";

        public string Message
        {
            get => field;
            set => SetProperty(ref field, value);
        } = "Hello World";

        public double Width
        {
            get => field;
            set => SetProperty<double>(ref field, value);
        } = 650d;

        public double Height
        {
            get => field;
            set => SetProperty<double>(ref field, value);
        } = 300d;

        public IEnumerable<Visibility> CloseButtonVisibilityList
        {
            get => Enum.GetValues(typeof(Visibility)).Cast<Visibility>().ToList();
        }

        public Visibility SelectedCloseButtonVisibility
        {
            get => field;
            set => SetProperty<Visibility>(ref field, value);
        } = Visibility.Visible;

        public string OkText
        {
            get => field;
            set => SetProperty(ref field, value);
        } = "确定";

        public string CancelText
        {
            get => field;
            set => SetProperty(ref field, value);
        } = "取消";

        public Visibility CancelButtonVisibility
        {
            get => field;
            set => SetProperty<Visibility>(ref field, value);
        }
        public string ResponseMessage
        {
            get => field;
            set => SetProperty(ref field, value);
        }

        public bool IsLoading
        {
            get => field;
            set => SetProperty<bool>(ref field, value);
        }
        #endregion

        #region RegisterPropertyChanged Method
        private void RegisterPropertyChanged()
        {
            this.PropertyChanged += (sender, e) =>
            {
                if (sender is ConfirmSampleViewModel)
                {
                    if (e.PropertyName == nameof(IsLoading) || e.PropertyName == nameof(IsConfirm))
                    {
                        (AlertCommand as DelegateCommand).RaiseCanExecuteChanged();
                        (ConfirmCommand as DelegateCommand).RaiseCanExecuteChanged();
                    }

                    if (e.PropertyName == nameof(IsConfirm))
                    {
                        CancelButtonVisibility = IsConfirm ? Visibility.Visible : Visibility.Collapsed;
                        Message= !IsConfirm ? $"{DateTime.Now.ToLocalTime():yyyy-MM-dd HH:mm:ss}" : "是否确定删除?";
                    }
                }
            };
        }
        #endregion

        #region Alert Command
        public ICommand AlertCommand { get; private set; }

        private void CreateAlertCommand()
        {
            AlertCommand = new DelegateCommand(executeMethod: async () =>
            {
                await ExecuteAlertCommandAsync();
            },
            canExecuteMethod: () =>
            {
                return !IsLoading && !IsConfirm;
            });
        }

        private async Task ExecuteAlertCommandAsync()
        {
            IsLoading = true;

            try
            {
                await _dialogViewService.AlertAsync(message: $"\"{this.Message}\".", title: this.Title,
                                                    windowCloseButtonVisibility: this.SelectedCloseButtonVisibility.ToString(),
                                                    width: this.Width, height: this.Height,
                                                    okText: this.OkText);
            }
            catch (Exception ex)
            {
                ResponseMessage = ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }
        #endregion

        #region Confirm Command
        public ICommand ConfirmCommand { get; private set; }

        private void CreateConfirmCommand()
        {
            ConfirmCommand = new DelegateCommand(executeMethod: async () =>
            {
                await ExecuteConfirmCommandAsync();
            },
            canExecuteMethod: () =>
            {
                return !IsLoading && IsConfirm;
            });
        }

        private async Task ExecuteConfirmCommandAsync()
        {
            IsLoading = true;

            try
            {
                var dialogResult = await _dialogViewService.ConfirmWhenAsync(message: $"\"{this.Message}\".", title: this.Title,
                                                                             windowCloseButtonVisibility: this.SelectedCloseButtonVisibility.ToString(), 
                                                                             width: this.Width, height: this.Height,
                                                                             okText: this.OkText, cancelText: this.CancelText);

                if (dialogResult)
                {
                    ResponseMessage = "OK";
                }
            }
            catch (Exception ex)
            {
                ResponseMessage = ex.Message;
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
