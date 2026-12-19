using MyFinancesInfo.Commands;
using MyFinancesInfo.Data;
using MyFinancesInfo.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace MyFinancesInfo.ViewModels
{
    public class StaticTransationViewModel : ViewModelBase
    {
        private MainWindowViewModel _mainWindowViewModel;
        private StatisticRepository _statisticRepository;
        public StaticTransationViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
            _statisticRepository = new StatisticRepository();
            BacktoMainWindowCommand = new RelayCommand(BackToMainWindow);

            LoadStatistic();
            LoadCategoryStatistic();
            LoadMonthStatistic();

        }
        public ICommand BacktoMainWindowCommand { get; set; }

        private decimal _outgoings;
        public decimal Outgoings
        {
            get { return _outgoings; }
            set
            {
                _outgoings = value;
                OnPropertyChanged();
            }
        }
        private ObservableCollection<CashData> _cashData;
        public ObservableCollection<CashData> CashData
        {
            get
            {
                return _cashData;
            }
            set
            {
                _cashData = value;
                OnPropertyChanged();
            }
        }

        private ObservableCollection<CashData> _monthCashData;
        public ObservableCollection<CashData> MonthCashData
        {
            get { return _monthCashData; }
            set
            {
                _monthCashData = value;
                OnPropertyChanged();
            }
        }

        private decimal _earnings;
        public decimal Earnings
        {
            get { return _earnings; }
            set
            {
                _earnings = value;
                OnPropertyChanged();
            }
        }

        private decimal _balance;
        public decimal Balance
        {
            get { return _balance; }
            set
            {
                _balance = value;
                OnPropertyChanged();
            }
        }

        private void LoadStatistic()
        {
            var transactions = _statisticRepository.GetTransactions();

            Outgoings = transactions.Where(x => x.TransactionType == TransactionType.spend).Sum(x => x.Cost);

            Earnings = transactions.Where(x => x.TransactionType == TransactionType.profit).Sum(x => x.Cost);

            Balance = Earnings - Outgoings;
        }

        private void LoadCategoryStatistic()
        {
            var transactions = _statisticRepository.GetTransactions();

            var earnings = transactions.Where(x => x.TransactionType == TransactionType.spend)
                .GroupBy(x => x.Category.Name)
                .Select(x => new CashData
                {
                    CategoryName = x.Key,
                    Cost = x.Sum(t => t.Cost)
                })
                .ToList();

            double maxCost = earnings.Count > 0
            ? (double)earnings.Max(x => x.Cost)
            : 0;

            foreach (var item in earnings)
            {
                item.BarHeight = maxCost > 0 ? (double)item.Cost / maxCost * 200 : 0;
            }

            CashData = new ObservableCollection<CashData>(earnings);
        }

        private void LoadMonthStatistic()
        {
            var transactions = _statisticRepository.GetTransactions();
            var monthData = transactions.GroupBy(x => new { x.Date.Year, x.Date.Month })
                .OrderBy(x => x.Key.Year)
                .ThenBy(x => x.Key.Month)
                .Select(x => new CashData
                {
                    Month = $"{x.Key.Month:D2}.{x.Key.Year}",

                    Earnings = x.Where(t => t.TransactionType == TransactionType.profit)
                    .Sum(t => t.Cost),

                    Outgoings = x.Where(t => t.TransactionType == TransactionType.spend)
                    .Sum(t => t.Cost),
                }).ToList();

            decimal maxValue = monthData.Count > 0 ? monthData.Max(x => Math.Max(x.Earnings, x.Outgoings)) : 0;

            foreach (var item in monthData)
            {            
                item.EarningsHeight = maxValue > 0 ?(double)(item.Earnings / maxValue) * 200 : 0;
                item.OutgoingsHeight = maxValue > 0 ?(double)(item.Outgoings / maxValue) * 200 : 0;
            }

            MonthCashData = new ObservableCollection<CashData>(monthData);
        }

        private void BackToMainWindow(object obj)
        {
            _mainWindowViewModel.IsMainViewVisible = true;
            _mainWindowViewModel.IsStaticViewVisible = false;
        }

    }
}
