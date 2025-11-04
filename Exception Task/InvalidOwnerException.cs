namespace Exception_Task;

public class InvalidOwnerException : Exception
{
    public InvalidOwnerException(string message = "Sahib adi bos olammaz") : base (message)
    {
        
    }
}