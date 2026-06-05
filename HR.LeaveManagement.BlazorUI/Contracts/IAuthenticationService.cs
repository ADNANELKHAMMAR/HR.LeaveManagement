namespace HR.LeaveManagement.BlazorUI.Contracts
{
    public interface IAuthenticationService
    {
        Task<bool> AuthenticateAsync(string email, string Password);
        Task<bool> RegisterAsync(string Firstname, string Lastname, string username, string email, string Password);
        Task Logout();
    }
}
