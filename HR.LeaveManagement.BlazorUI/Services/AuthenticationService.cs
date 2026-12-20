using Blazored.LocalStorage;
using HR.LeaveManagement.BlazorUI.Contracts;
using HR.LeaveManagement.BlazorUI.Providers;
using HR.LeaveManagement.BlazorUI.Services.Base;
using Microsoft.AspNetCore.Components.Authorization;

namespace HR.LeaveManagement.BlazorUI.Services
{
    public class AuthenticationService : BaseHttpService, IAuthenticationService
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        public AuthenticationService(IClient client, ILocalStorageService localService,
                                    AuthenticationStateProvider authenticationStateProvider)
            : base(client, localService)
        {
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task<bool> AuthenticateAsync(string email, string Password)
        {
            AuthRequest authRequest = new AuthRequest() { Email = email, Password = Password };
            var AuthResponse = await _client.LoginAsync(authRequest);
            if (!string.IsNullOrEmpty(AuthResponse.Token))
            {
                await _localService.SetItemAsync<string>("token", AuthResponse.Token);
                await ((ApiAuthenticationStateProvider)_authenticationStateProvider).LoggedIn();
                return true;
            }
            return false;
        }

        public async Task Logout()
        {
            await ((ApiAuthenticationStateProvider)_authenticationStateProvider).LoggedOut();
        }

        public async Task<bool> RegisterAsync(string Firstname, string Lastname, string username, string email, string Password)
        {
            RegistrationRequest request = new RegistrationRequest()
            {
                Email = email,
                FirstName = Firstname,
                LastName = Lastname,
                Password = Password,
                UserName = username
            };
            var response = await _client.RegisterAsync(request);
            if (!string.IsNullOrEmpty(response.UserId))
            {
                return true;
            }
            return false;
        }
    }
}
