using Microsoft.EntityFrameworkCore;
using MyFinancesInfo.Models.Converters;
using MyFinancesInfo.Models.Domains;
using MyFinancesInfo.Models.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace MyFinancesInfo.Data
{
    public class Repository
    {
        public List<Category> GetCategories()
        {
            using (var context = new ApplicationDbContext())
            {
                return context.Categories.ToList();
            }
        }

        public List<TransactionWrapper> GetTransactions(int categoryId)
        {
            using (var context = new ApplicationDbContext())
            {
                var transactions = context.Transactions
                    .Include(x => x.Category)
                    .AsQueryable();

                if (categoryId != 0)
                {
                    transactions = transactions.Where(x => x.CategoryId == categoryId);
                }

                return transactions.ToList().Select(x => x.ToWrapper()).ToList();

            }
        }

        public void DeleteTransaction(int id)
        {
            using (var context = new ApplicationDbContext())
            {
                var transactionToDelete = context.Transactions.Find(id);

                context.Transactions.Remove(transactionToDelete);

                context.SaveChanges();
            }
        }

        public void UpdateTransaction(TransactionWrapper transactionWrapper)
        {
            var transaction = transactionWrapper.ToDao();

            using (var context = new ApplicationDbContext())
            {
                UpdateTransactionProperties(context, transaction);

                context.SaveChanges();
            }
        }

        private void UpdateTransactionProperties(ApplicationDbContext context, Transaction transaction)
        {
            var transactionToUpdate = context.Transactions.Find(transaction.Id);
            transactionToUpdate.Date = transaction.Date;
            transactionToUpdate.Name = transaction.Name;
            transactionToUpdate.Description = transaction.Description;
            transactionToUpdate.Cost = transaction.Cost;
            transactionToUpdate.TransactionType = transaction.TransactionType;
            transactionToUpdate.CategoryId = transaction.CategoryId;
        }

        public void AddTransaction(TransactionWrapper transactionWrapper)
        {
            var transation = transactionWrapper.ToDao();

            using (var context = new ApplicationDbContext())
            {
                var dbTransaction = context.Transactions.Add(transation);

                context.SaveChanges();
            }
        }
    }
}
