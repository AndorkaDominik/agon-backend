namespace BLL.Exceptions;

public class WorkoutSessionNotFoundException : Exception
{
    public WorkoutSessionNotFoundException(string message) : base(message) { }
}
