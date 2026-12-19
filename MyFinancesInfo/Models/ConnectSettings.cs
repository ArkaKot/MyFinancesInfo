using MyFinancesInfo.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MyFinancesInfo.Models
{
    public class ConnectSettings : IDataErrorInfo
    {
        private bool _isServerAddresValid;
        private bool _isServerNameValid;
        private bool _isBaseNameValid;
        private bool _isUserBaseNameValid;
        private bool _isUserBasePasswordValid;

        public string ServerAddres
        {
            get
            {
                return Settings.Default.ServerAddres;
            }
            set
            {
                Settings.Default.ServerAddres = value;
            }
        }

        public string ServerName
        {
            get
            {
                return Settings.Default.ServerName;
            }
            set
            {
                Settings.Default.ServerName = value;
            }
        }
        public string BaseName
        {
            get
            {
                return Settings.Default.BaseName;
            }
            set
            {
                Settings.Default.BaseName = value;
            }
        }
        public string UserBaseName
        {
            get
            {
                return Settings.Default.UserBaseName;
            }
            set
            {
                Settings.Default.UserBaseName = value;
            }
        }
        public string UserBasePassword
        {
            get
            {
                return Settings.Default.UserBasePassword;
            }
            set
            {
                Settings.Default.UserBasePassword = value;
            }
        }

        public void Save()
        {
            Settings.Default.Save();
        }

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(ServerAddres):
                        if (string.IsNullOrWhiteSpace(ServerAddres))
                        {
                            Error = "Pole Adres serwera jest wymagane.";
                            _isServerAddresValid = false;
                        }
                        else
                        {
                            Error = string.Empty;
                            _isServerAddresValid = true;
                        }
                        break;
                    case nameof(ServerName):
                        if (string.IsNullOrWhiteSpace(ServerName))
                        {
                            Error = "Pole Nazwa serwera jest wymagane.";
                            _isServerNameValid = false;
                        }
                        else
                        {
                            Error = string.Empty;
                            _isServerNameValid = true;
                        }
                        break;
                    case nameof(BaseName):
                        if (string.IsNullOrWhiteSpace(BaseName))
                        {
                            Error = "Pole baza danych jest wymagane.";
                            _isBaseNameValid = false;
                        }
                        else
                        {
                            Error = string.Empty;
                            _isBaseNameValid = true;
                        }
                        break;
                    case nameof(UserBaseName):
                        if (string.IsNullOrWhiteSpace(UserBaseName))
                        {
                            Error = "Pole użytkownik bazy danych jest wymagane.";
                            _isUserBaseNameValid = false;
                        }
                        else
                        {
                            Error = string.Empty;
                            _isUserBaseNameValid = true;
                        }
                        break;
                    case nameof(UserBasePassword):
                        if (string.IsNullOrWhiteSpace(UserBasePassword))
                        {
                            Error = "Pole hasło jest wymagane.";
                            _isUserBasePasswordValid = false;
                        }
                        else
                        {
                            Error = string.Empty;
                            _isUserBasePasswordValid = true;
                        }
                        break;
                    default:
                        break;
                }

                return Error;
            }
        }
        public string Error { get; set; }

        public bool IsValid
        {
            get
            {
                return _isServerAddresValid && _isServerNameValid && _isBaseNameValid && _isUserBaseNameValid && _isUserBasePasswordValid;
            }
        }
    }
}
