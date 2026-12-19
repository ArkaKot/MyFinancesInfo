using MyFinancesInfo.Models.Wrappers;
using MyFinancesInfo.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyFinancesInfo.Views
{
    /// <summary>
    /// Logika interakcji dla klasy AddEditTransactionPanel.xaml
    /// </summary>
    public partial class AddEditTransactionPanel : UserControl
    {
        public AddEditTransactionPanel()
        {
            InitializeComponent();

        }
        //public AddEditTransactionPanel(TransactionWrapper transaction = null)
        //{
        //    InitializeComponent();

        //    DataContext = new AddEditTransactionPanelViewModel(transaction);
        //}
    }
}
