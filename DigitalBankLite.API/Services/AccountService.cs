using DigitalBankLite.API.Interfaces;
using DigitalBankLite.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalBankLite.API.Services
{
    public class AccountService : IAccountService
    {
        private readonly BankDbContext _context;

        public AccountService(BankDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Account>> GetAccountsAsync(int userId)
        {
            return await _context.Accounts
                .Where(a => a.CustomerId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetTransactionsAsync(int accountId, int userId)
        {
            // Validate ownership
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == accountId && a.CustomerId == userId);
            if (account == null)
            {
                // In a real app, maybe throw specific exception or return empty
                return new List<Transaction>();
            }

            return await _context.Transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.TxnDateTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetAllTransactionsAsync(int userId)
        {
            // Join Transactions with Accounts to verify ownership and get details
             var transactions = await _context.Transactions
                .Include(t => t.Account)
                .Where(t => t.Account!.CustomerId == userId)
                .OrderByDescending(t => t.TxnDateTime)
                .Select(t => new
                {
                    t.Id,
                    t.TxnDateTime,
                    t.Description,
                    t.Type,
                    t.Amount,
                    t.BalanceAfterTxn,
                    AccountType = t.Account!.AccountType,
                    AccountNumber = t.Account.AccountNumber
                })
                .ToListAsync();
            
            return transactions;
        }

        public async Task<(bool Success, string Message, Transaction? Transaction)> DepositAsync(int accountId, decimal amount, int userId)
        {
             if (amount <= 0)
            {
                return (false, "Deposit amount must be greater than zero.", null);
            }

            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == accountId && a.CustomerId == userId);
            if (account == null)
            {
                return (false, "Account not found or access denied.", null);
            }

            if (account.Status != "Active")
            {
                return (false, "Account is inactive.", null);
            }

            account.Balance += amount;

            var transaction = new Transaction
            {
                AccountId = account.Id,
                Amount = amount,
                Type = "Credit",
                Description = "Cash Deposit",
                TxnDateTime = DateTime.UtcNow,
                BalanceAfterTxn = account.Balance
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return (true, "Deposit successful.", transaction);
        }
    }
}
