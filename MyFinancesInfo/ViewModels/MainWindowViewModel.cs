using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using MyFinancesInfo.Commands;
using MyFinancesInfo.Data;
using MyFinancesInfo.Models.Domains;
using MyFinancesInfo.Models.Wrappers;
using MyFinancesInfo.Services;
using MyFinancesInfo.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MyFinancesInfo.ViewModels
{
   
    public class MainWindowViewModel : ViewModelBase
    {
        private bool _isStaticViewVisible = false;
        private bool _isMainViewVisible = true;
        private PDFCreator _pdfCreator = new PDFCreator();
        private Repository _repository = new Repository();
        public MainWindowViewModel()
        {
            AddTransactionCommand = new RelayCommand(AddEditTransaction);
            EditTransactionCommand = new RelayCommand(AddEditTransaction, canEditDeleteTransaction);
            DeleteTransactionCommand = new AsyncRelayCommand(DeleteTransaction, canEditDeleteTransaction);
            RefreshTransactionCommand = new RelayCommand(RefreshTransaction);
            LoadedWindowCommand = new RelayCommand(LoadedConnectWindow);
            StatisticTransactionCommand = new RelayCommand(StaticTransaction);
            GeneratePDFCommand = new RelayCommand(GeneratePDF, canGeneratePDF);

            _transactionAddEditPanel = new AddEditTransactionPanelViewModel();

            LoadedConnectWindow(null);

        }

        public ICommand AddTransactionCommand { get; set; }
        public ICommand EditTransactionCommand { get; set; }
        public ICommand DeleteTransactionCommand { get; set; }
        public ICommand RefreshTransactionCommand { get; set; }
        public ICommand LoadedWindowCommand { get; set; }
        public ICommand StatisticTransactionCommand { get; set; }
        public ICommand GeneratePDFCommand { get; set; }

        private TransactionWrapper _selectedTransaction;
        public TransactionWrapper SelectedTransaction
        {
            get
            {
                return _selectedTransaction;
            }
            set
            {
                _selectedTransaction = value;
                OnPropertyChanged();
            }
        }

        public bool IsStaticViewVisible
        {
            get
            {
                return _isStaticViewVisible;
            }
            set
            {
                _isStaticViewVisible = value;
                OnPropertyChanged();
            }
        }

        public bool IsMainViewVisible
        {
            get { return _isMainViewVisible; }
            set
            {
                _isMainViewVisible = value;
                OnPropertyChanged();
            }
        }
        private Page _statisticPage;

        public Page StatisticPage
        {
            get { return _statisticPage; }
            set
            {
                _statisticPage = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<TransactionWrapper> _transactions;
        public ObservableCollection<TransactionWrapper> Transactions
        {
            get { return _transactions; }
            set
            {
                _transactions = value;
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

        private AddEditTransactionPanelViewModel _transactionAddEditPanel;
        public AddEditTransactionPanelViewModel TransactionAddEditPanel
        {
            get { return _transactionAddEditPanel; }
            set
            {
                _transactionAddEditPanel = value;
                OnPropertyChanged();
            }
        }

        private void GeneratePDF(object obj)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "Pliki PDF (*.pdf)|*.pdf";
            saveFileDialog.FileName = "ListaTransakcji.pdf";

            if (saveFileDialog.ShowDialog() == true)
            {
                _pdfCreator.GenerateGrid(Transactions.ToList(), saveFileDialog.FileName);
            }
        }

        private bool canGeneratePDF(object obj)
        {
            if (Transactions == null || Transactions.Count == 0)
                return false;
            else 
                return true;
        }

        private void InitCategory()
        {
            var categories = _repository.GetCategories();

            categories.Insert(0, new Category { Id = 0, Name = "Wszystkie" });

            Categories = new ObservableCollection<Category>(categories);

            SelectedCategoryId = 0;
        }

        private void StaticTransaction(object obj)
        {
            StatisticPage = new StaticTransictionView(this);
            IsStaticViewVisible = true;
            IsMainViewVisible = false;

        }

        private async void LoadedConnectWindow(object obj)
        {
            if (!IsValidConnectionToDatabase())
            {

                var dialog = MessageBox.Show($"Nie można połączyć się z bazą danych. Czy chcesz zmienić ustawienia?", "Błąd połączenia", MessageBoxButton.YesNo);

                if (dialog == MessageBoxResult.No)
                {
                    Application.Current.Shutdown();
                }
                else
                {
                    var connectSettingsWindow = new ConnectingSettingsView(false);
                    connectSettingsWindow.ShowDialog();
                }
            }
            else
            {
                RefreshListTransaction();
                InitCategory();
            }
        }
        private void RefreshTransaction(object obj)
        {
            RefreshListTransaction();
        }

        private async Task DeleteTransaction(object arg)
        {
            var Window = Application.Current.MainWindow as Window;

            var dialog = MessageBox.Show($"Czy na pewno chcesz usunąć transakcje o nazwie {SelectedTransaction.Name}?", "Usuwanie transakcji", MessageBoxButton.YesNo);

            if (dialog != MessageBoxResult.Yes)
                return;
            _repository.DeleteTransaction(SelectedTransaction.Id);

            RefreshListTransaction();

        }

        private void RefreshListTransaction()
        {
            Transactions = new ObservableCollection<TransactionWrapper>(_repository.GetTransactions(SelectedCategoryId));
        }

        private bool canEditDeleteTransaction(object obj)
        {
            return SelectedTransaction != null;
        }

        private void AddEditTransaction(object obj)
        {
            TransactionAddEditPanel = new AddEditTransactionPanelViewModel(obj as TransactionWrapper);

            TransactionAddEditPanel.IsOpenTransactionPanel = true;

            TransactionAddEditPanel.PropertyChanged += TransactionAddEditPanel_PropertyChanged;

        }

        private void TransactionAddEditPanel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            RefreshListTransaction();
        }

        private bool IsValidConnectionToDatabase()
        {
            try
            {
                using (var context = new ApplicationDbContext())
                {
                    context.Database.OpenConnection();
                    context.Database.CloseConnection();
                }
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

    }
}
