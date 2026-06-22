namespace Wallet.Models;

public class WalletAccount
{
    public int Id { get; set; }
    public int UserId { get; set; }          
    public decimal Balance { get; set; }     

    public List<WalletTransaction> Transactions { get; set; } = new();
}