namespace HR.LeaveManagement.Application.Exceptions
{
    // The caller is signed in but may not act on this resource (for example, another employee's request).
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message) : base(message)
        {
        }
    }
}
