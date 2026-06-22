using Wallet.Models;

namespace Wallet.Services;

public interface IWalletService
{
    WalletAccount GetOrCreate(int userId);
    decimal GetBalance(int userId);
    WalletAccount Credit(int userId, decimal amount);
    WalletAccount Debit(int userId, decimal amount);
    List<WalletTransaction> GetTransactions(int userId);
}
