using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MyFinancesInfo.Models.Wrappers
{
    public class CategoryWrapper : IDataErrorInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string this[string columnName]
        {
            get
            {
                switch(columnName)
                {
                    case nameof(Id):
                        if (Id == 0)
                        {
                            Error = "Pole Kategoria jest wymagane!";
                        }
                        else
                        {
                            Error = string.Empty;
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
                return string.IsNullOrWhiteSpace(Error);
            }
        }
    }
}
