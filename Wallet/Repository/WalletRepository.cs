using Microsoft.EntityFrameworkCore;
using Wallet.Data;
using Wallet.Models;

namespace Wallet.Repository;

public class WalletRepository : IWalletRepository
{
    private readonly WalletDbContext _db;
    public WalletRepository(WalletDbContext db) => _db = db;

    public WalletAccount? GetByUserId(int userId)
        => _db.Wallets.Include(w => w.Transactions)
                      .AsNoTracking()
                      .FirstOrDefault(w => w.UserId == userId);

    public WalletAccount CreateForUser(int userId)
    {
        var existing = _db.Wallets.FirstOrDefault(w => w.UserId == userId);
        if (existing is not null) return existing;

        var wallet = new WalletAccount { UserId = userId, Balance = 0m };
        _db.Wallets.Add(wallet);
        _db.SaveChanges();
        return wallet;
    }

    public bool Save(WalletAccount wallet)
    {
        var tracked = _db.Wallets.Include(w => w.Transactions).FirstOrDefault(w => w.Id == wallet.Id);
        if (tracked is null)
        {
            _db.Wallets.Add(wallet);
        }
        else
        {
            tracked.Balance = wallet.Balance;

            foreach (var tx in wallet.Transactions)
            {
                if (tx.Id == 0)
                {
                    tx.WalletAccountId = tracked.Id;
                    _db.Transactions.Add(tx);
                }
            }
        }
        _db.SaveChanges();
        return true;
    }

    public List<WalletTransaction> GetTransactions(int userId)
    {
        var walletId = _db.Wallets.Where(w => w.UserId == userId).Select(w => w.Id).FirstOrDefault();
        if (walletId == 0) return new();

        return _db.Transactions.AsNoTracking()
                 .Where(t => t.WalletAccountId == walletId)
                 .OrderByDescending(t => t.OccurredAtUtc)
                 .ToList();
    }
}