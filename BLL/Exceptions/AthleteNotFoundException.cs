namespace BLL.Exceptions;

public class AthleteNotFoundException : Exception
{
    public AthleteNotFoundException(string message = "Athlete not found for the authenticated user.") : base(message) { }
}
