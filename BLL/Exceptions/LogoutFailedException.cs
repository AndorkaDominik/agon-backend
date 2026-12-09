namespace BLL.Exceptions;

public class LogoutFailedException : Exception
{
    public LogoutFailedException(string message) : base(message) { }
}
