using Blazored.LocalStorage;

namespace HR.LeaveManagement.BlazorUI.Services.Base
{
    public class BaseHttpService
    {
        protected IClient _client;
        protected readonly ILocalStorageService _localService;
        public BaseHttpService(IClient client, ILocalStorageService localService)
        {
            _client = client;
            _localService = localService;
        }

        

        protected Response<Guid> ConvertApiException<Guid>(ApiException ex)
        {
            if (ex.StatusCode == 400)
            {
                return new Response<Guid>
                {
                    Message = "Invalid data was submitted",
                    Success = false,
                    ValidationErrors = ex.Response
                };
            }
            else if (ex.StatusCode == 404)
            {
                return new Response<Guid>
                {
                    Message = "The record was not found",
                    Success = false,
                    ValidationErrors = ex.Response
                };
            }

            else
            {
                return new Response<Guid>
                {
                    Message = "Something went wrong ,please try again later",
                    Success = false,
                    ValidationErrors = ex.Response
                };
            }
        }
        //protected async Task AddBearerToken()
        //{
        //    var token = await _localService.GetItemAsync<string>("token");
        //    if (token!=null)
        //    {
        //        _client.httpClient.DefaultRequestHeaders.Authorization =
        //            new System.Net.Http.Headers.AuthenticationHeaderValue
        //            ("Bearer", token);
        //    }
        //}
    }
}
