using MyFinancesInfo.Commands;
using MyFinancesInfo.Data;
using MyFinancesInfo.Models;
using MyFinancesInfo.Models.Domains;
using MyFinancesInfo.Models.Wrappers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Transactions;
using System.Windows;
using System.Windows.Input;

namespace MyFinancesInfo.ViewModels
{
    public class AddEditTransactionPanelViewModel : ViewModelBase
    {
        private Repository _repository = new Repository();
        public AddEditTransactionPanelViewModel(TransactionWrapper transaction = null)
        {
           

            CloseCommand = new RelayCommand(Close);
            ConfirmCommand = new RelayCommand(Confirm, canConfirm);

            if (transaction == null)
            {
                Transaction = new TransactionWrapper();
            }
            else
            {
                Transaction = transaction;
                IsUpdate = true;
            }

            Transaction.Date = DateTime.Now;

            InitCategories();
        }

        public ICommand CloseCommand { get; set; }
        public ICommand ConfirmCommand { get; set; }


        public IEnumerable<KeyValuePair<TransactionType, string>> TransactionTypes
        {
            get
            {
                return new[]
                {
            new KeyValuePair<TransactionType, string>(TransactionType.spend, "Wydatek"),
            new KeyValuePair<TransactionType, string>(TransactionType.profit, "Przychód"),
        };
            }
        }
        private TransactionWrapper _transaction;
        public TransactionWrapper Transaction
        {
            get { return _transaction; }
            set
            {
                _transaction = value;
                OnPropertyChanged();
            }
        }

        private bool _isOpenTransactionPanel;
        public bool IsOpenTransactionPanel
        {
            get { return _isOpenTransactionPanel; }
            set
            {
                _isOpenTransactionPanel = value;
                OnPropertyChanged();
            }
        }

        private bool _isUpdate;

        public bool IsUpdate
        {
            get { return _isUpdate; }
            set
            {
                _isUpdate = value;
                OnPropertyChanged();
            }
        }

        private int _selectedCategoryId;
        public int SelectedCategoryId
        {
            get { return _selectedCategoryId; }
            set
            {
                _selectedCategoryId = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<Category> _category;
        public ObservableCollection<Category> Categories
        {
            get { return _category; }
            set
            {
                _category = value;
                OnPropertyChanged();
            }
        }

        private void InitCategories()
        {
            var categories = _repository.GetCategories();
            categories.Insert(0, new Category { Id = 0, Name = "-- BRAK --" });

            Categories = new ObservableCollection<Category>(categories);

            SelectedCategoryId = Transaction.Category.Id;
        }

        private void Confirm(object obj)
        {
            if (!Transaction.IsValid)
                return;

            if (!IsUpdate)
                AddTransaction();
            else
                UpdateTransaction();

            Close(obj);

        }
        private bool canConfirm(object obj)
        {
            if (!Transaction.IsValid)
                return false;
            else
                return true;
        }

        private void UpdateTransaction()
        {
            _repository.UpdateTransaction(Transaction);
        }

        private void AddTransaction()
        {
            _repository.AddTransaction(Transaction);
        }
        private void Close(object obj)
        {
          IsOpenTransactionPanel = false;
        }
       
    }
}
