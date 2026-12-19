using Microsoft.Identity.Client.NativeInterop;
using MyFinancesInfo.Models.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MyFinancesInfo.Models.Wrappers
{
    public class TransactionWrapper : IDataErrorInfo
    {
        private bool _isCostValid;
        private bool _isNameValid;

        public TransactionWrapper()
        {
            Category = new CategoryWrapper();
        }

        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public Decimal Cost { get; set; }
        public TransactionType TransactionType { get; set; }
        public CategoryWrapper Category { get; set; }

        public string TransactionTypeName
        {
            get
            {
                return TransactionType == TransactionType.spend
                    ? "Wydatek"
                    : "Przychód";
            }
        }
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Cost):
                        if (Cost <= 0)
                        {
                            Error = "Pole cena jest wymagane!";
                            _isCostValid = false;
                        }
                        else
                        {
                            Error = string.Empty;
                            _isCostValid = true;
                        }
                        break;
                    case nameof(Name):
                        if (string.IsNullOrWhiteSpace(Name))
                        {
                            Error = "Pole nazwa jest wymagane!";
                            _isNameValid = false;
                        }
                        else
                        {
                            Error = string.Empty;
                            _isNameValid = true;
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
                return _isCostValid && _isNameValid && Category.IsValid;
            }
        }

    }
}
