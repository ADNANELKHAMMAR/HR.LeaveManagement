namespace HR.LeaveManagement.BlazorUI.Services.Base
{
    public partial class Client : IClient
    {
        public HttpClient httpClient
        {
            get { return _httpClient; }
        }
    }
}
