namespace Exception_Task;

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message = "Balansda olandan daha cox mebleg teleb edilir") : base(message)
    {
        
    }
}