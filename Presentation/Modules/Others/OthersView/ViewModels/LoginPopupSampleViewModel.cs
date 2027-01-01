using Aksl.Dialogs.Services;
using Aksl.Infrastructure;
using Aksl.Infrastructure.Events;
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
    public class LoginPopupSampleViewModel : BindableBase, INavigationAware
    {
        #region Members
        private readonly IDialogViewService _dialogViewService;
        #endregion

        #region Constructors
        public LoginPopupSampleViewModel()
        {
            _dialogViewService = PrismUnityExtensions.GetDialogViewService();

            CreateOpenLoginPopupCommand();
            RegisterPropertyChanged();
        }
        #endregion

        #region Properties
        public string Title
        {
            get => field;
            set => SetProperty(ref field, value);
        }= "请 登 陆";

        public double Width
        {
            get => field;
            set => SetProperty<double>(ref field, value);
        } = 650d;

        public double Height
        {
            get => field;
            set => SetProperty<double>(ref field, value);
        } = 350d;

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

        public IEnumerable<PackIconKind> OkIconKindList
        {
            get => Enum.GetValues(typeof(PackIconKind)).Cast<PackIconKind>().ToList().Take(20);
        }

        public PackIconKind SelectedOkIconKind
        {
            get => field;
            set => SetProperty<PackIconKind>(ref field, value);
        }= PackIconKind.AccountAdd;
        
        public string OkToolTip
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
        }= Visibility.Collapsed;

        public string UserNameWater
        {
            get => field;
            set => SetProperty(ref field, value);
        } = "用户名";

        public string PasswordWater
        {
            get => field;
            set => SetProperty(ref field, value);
        } = "密码";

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
                if (sender is LoginPopupSampleViewModel)
                {
                    if (e.PropertyName == nameof(IsLoading) )
                    {
                        (OpenLoginPopupCommand as DelegateCommand).RaiseCanExecuteChanged();
                    }
                }
            };
        }
        #endregion

        #region Open LoginPopup Command
        public ICommand OpenLoginPopupCommand { get; private set; }

        private void CreateOpenLoginPopupCommand()
        {
            OpenLoginPopupCommand = new DelegateCommand(executeMethod: async () =>
            {
                await ExecuteOpenLoginPopupCommandAsync();
            },
            canExecuteMethod: () =>
            {
                return !IsLoading ;
            });
        }

        private async Task ExecuteOpenLoginPopupCommandAsync()
        {
            IsLoading = true;

            try
            {
                var parameters = new DialogParameters {{"Title",this.Title },{ "WindowCloseButtonVisibility",this.SelectedCloseButtonVisibility.ToString()},
                                                      {"Width", this.Width },{"Height",this.Height },
                                                      {"OkText",this.OkText },{"OkIconKind",SelectedOkIconKind},{"OkToolTip",this.OkToolTip  },{"CancelText",CancelText  },
                                                      {"UserNameWater",UserNameWater  },{"PasswordWater",PasswordWater  }};

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));

                var dialogResult = await _dialogViewService.ShowDialogAsync(contentName: "LoginPopupView", parameters: parameters, cancellationToken: CancellationToken.None);

                if (dialogResult is null)
                {
                    ResponseMessage = "对话框返回结果为空";
                }

                if (dialogResult.Result == ButtonResult.Cancel)
                {
                    ResponseMessage = "用户点击了取消按钮";
                }
                else if (dialogResult.Result == ButtonResult.OK)
                {
                    ResponseMessage = "OK";
                }
            }
            catch (OperationCanceledException ocex)
            {
                ResponseMessage = ocex.Message;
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
