namespace BLL.Exceptions;

public class UserTypeNotSupportedException : Exception
{
    public UserTypeNotSupportedException(string message) : base(message) { }
}
