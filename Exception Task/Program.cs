namespace Exception_Task;

class Program
{
    static void Main(string[] args)
    {
        BankAccount bankAccount = new BankAccount(12, "asif", 12123);
        bankAccount.Deposit(100);
        bankAccount.Withdraw(1000);
        bankAccount.Deposit(-234);
        bankAccount.Withdraw(1312341241241212);
    }
}