namespace BLL.Exceptions;

public class UserNotAuthenticatedException : Exception
{
    public UserNotAuthenticatedException() : base("User is not authenticated.") { }
}
