
using Blazored.LocalStorage;

namespace HR.LeaveManagement.BlazorUI.Handlers
{
    public class JwtAuthorizationMessageHandler : DelegatingHandler 
    {
        private readonly ILocalStorageService _localService;

        public JwtAuthorizationMessageHandler(ILocalStorageService localService)
        {
            _localService = localService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _localService.GetItemAsync<string>("token");
            if (token != null)
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
