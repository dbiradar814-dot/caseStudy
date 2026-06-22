using Wallet.Models;
using Wallet.Repository;

namespace Wallet.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _repo;

    public WalletService(IWalletRepository repo) => _repo = repo;

    public WalletAccount GetOrCreate(int userId)
        => _repo.GetByUserId(userId) ?? _repo.CreateForUser(userId);

    public decimal GetBalance(int userId)
        => GetOrCreate(userId).Balance;

    public WalletAccount Credit(int userId, decimal amount)
    {
        if (amount <= 0) throw new Exception("Amount must be > 0");

        var wallet = _repo.GetByUserId(userId) ?? _repo.CreateForUser(userId);
        wallet.Balance += amount;
        wallet.Transactions.Add(new WalletTransaction
        {
            Amount = amount,
            Type = "Credit"
        
        });

        _repo.Save(wallet);
        return _repo.GetByUserId(userId)!;
    }

    public WalletAccount Debit(int userId, decimal amount)
    {
        if (amount <= 0) throw new Exception("Amount must be > 0");

Console.WriteLine("*********DeBIt Function From Wallet Service **************");
        var wallet = _repo.GetByUserId(userId) ?? _repo.CreateForUser(userId);
        
        Console.WriteLine("Wallet Received ++++");
        Console.WriteLine("Balanacce Of Of our WAllet"+wallet.Balance);

        if (wallet.Balance < amount) throw new Exception("Insufficient balance");

        wallet.Balance -= amount;
        wallet.Transactions.Add(new WalletTransaction
        {
            Amount = amount,
            Type = "Debit",
           
        });

        _repo.Save(wallet);
        return _repo.GetByUserId(userId)!;
    }

    public List<WalletTransaction> GetTransactions(int userId)
        => _repo.GetTransactions(userId);
}