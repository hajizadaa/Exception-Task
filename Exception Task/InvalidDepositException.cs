namespace Exception_Task;

public class InvalidDepositException : Exception
{
    public InvalidDepositException(string message = "Hesaba menfi mebleg elave edilemmez") : base(message)
    {
        
    }
}