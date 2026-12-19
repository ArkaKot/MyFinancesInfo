using MyFinancesInfo.Commands;
using MyFinancesInfo.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MyFinancesInfo.ViewModels
{
    class ConnectingSettingsViewModel : ViewModelBase
    {
        private ConnectSettings _connectSettings;
        private readonly bool _canCloseWindow;

        public ConnectSettings ConnectSettings
        {
            get
            {
                return _connectSettings;
            }
            set
            {
                _connectSettings = value;
                OnPropertyChanged();
            }
        }

        public ConnectingSettingsViewModel(bool canCloseWindow)
        {
            CloseCommand = new RelayCommand(Close);
            ConfirmCommand = new RelayCommand(Confirm, canConfirm);
            _connectSettings = new ConnectSettings();
            _canCloseWindow = canCloseWindow;
        }



        public ICommand CloseCommand { get; set; }
        public ICommand ConfirmCommand { get; set; }

        private void Confirm(object obj)
        {
            if (!ConnectSettings.IsValid)
                return;

            ConnectSettings.Save();
            RestartApplication();

        }
        private bool canConfirm(object obj)
        {
            if (!ConnectSettings.IsValid)
                return false;
            else
                return true;
        }

        private void Close(object obj)
        {
            if (_canCloseWindow)
                CloseWindow(obj as Window);
            else
                Application.Current.Shutdown();

        }

        private void CloseWindow(Window window)
        {
            window.Close();
        }

        private void RestartApplication()
        {
            System.Diagnostics.Process.Start(Application.ResourceAssembly.Location);
            Application.Current.Shutdown();
        }
    }
}
