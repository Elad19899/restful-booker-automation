using Newtonsoft.Json;
using RestSharp;
using RestfulBookerAutomation.Tests.API.Models;
using System.Threading.Tasks;

namespace RestfulBookerAutomation.Tests.API.Clients
{
    public class ApiClient
    {
        private readonly RestClient _client;
        private string _token;

        public ApiClient()
        {
            _client = new RestClient("https://automationintesting.online");
        }

        public async Task Authenticate()
        {
            var request = new RestRequest("/auth/login", Method.Post);
            request.AddJsonBody(new AuthRequest());
            var response = await _client.ExecuteAsync(request);
            if (response.IsSuccessful && response.Content != null)
            {
               var tokenHolder = JsonConvert.DeserializeObject<AuthResponse>(response.Content);
               if (tokenHolder != null) _token = tokenHolder.Token;
            }
        }

        public async Task<RestResponse> CreateBooking(Booking booking)
        {
            var request = new RestRequest("/booking", Method.Post);
            request.AddJsonBody(booking);
            return await _client.ExecuteAsync(request);
        }

        public async Task<RestResponse> GetBooking(int id)
        {
            var request = new RestRequest($"/booking/{id}", Method.Get);
            return await _client.ExecuteAsync(request);
        }

        public async Task<RestResponse> DeleteBooking(int id)
        {
            var request = new RestRequest($"/booking/{id}", Method.Delete);
            if (!string.IsNullOrEmpty(_token))
                request.AddCookie("token", _token);
            return await _client.ExecuteAsync(request);
        }
        testing purposes only
        public void SetToken(string token)
        {            _token = token;
        }
    }
}
