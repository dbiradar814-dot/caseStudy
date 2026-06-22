namespace Wallet.Models;

public class WalletTransaction
{
    public int Id { get; set; }

    public int WalletAccountId { get; set; }
    public WalletAccount? Wallet { get; set; }

    public decimal Amount { get; set; }      
    public string Type { get; set; } = "";   
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}