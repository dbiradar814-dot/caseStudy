using Wallet.Models;

namespace Wallet.Repository;

public interface IWalletRepository
{
    WalletAccount? GetByUserId(int userId);
    WalletAccount CreateForUser(int userId);
    bool Save(WalletAccount wallet);            
    List<WalletTransaction> GetTransactions(int userId);
}