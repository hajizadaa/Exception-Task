namespace Exception_Task;

public class BankAccount
{
    public int Id { get; set; }
    public string Owner { get; set; }
    public decimal Balance { get; set; }

    public BankAccount(int id, string owner, decimal balance)
    {
        if (string.IsNullOrEmpty(owner))
            throw new InvalidOwnerException();
        Id = id;
        Owner = owner;
        Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount < 0)
            throw new InvalidDepositException();
        Balance += amount;
        Console.WriteLine($"{amount} manat hesaba elave edildi");
    }

    public void Withdraw(decimal amount)
    {
        if (amount < 0)
            throw new InvalidWithdrawException();
        if (Balance < amount)
            throw new InsufficientFundsException();
        Balance -= amount;
        Console.WriteLine($"Hesabdan {amount} manat cixildi");
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Hesabinizda {Balance} manat pul var");
    }
}