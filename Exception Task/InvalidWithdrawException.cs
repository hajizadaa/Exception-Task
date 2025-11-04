namespace Exception_Task;

public class InvalidWithdrawException : Exception
{
    public InvalidWithdrawException(string message = "Hesabdan menfi mebleg cixilammaz") : base(message)
    {
        
    }
}