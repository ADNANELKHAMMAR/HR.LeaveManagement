namespace HR.LeaveManagement.Domain.Exceptions
{
    // A business rule was broken, for example approving a cancelled request.
    // The API turns it into a 400 Bad Request with this message.
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message)
        {
        }
    }
}
