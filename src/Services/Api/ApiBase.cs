using System.Net;
using System.Text;
using RestSharp;
using UiTests.Common;
using UiTests.Services.Api.Models;

namespace UiTests.Services.Api
{
    public abstract class ApiBase
    {
        public ApiBase()
        {
            BaseUrl = Variables.GetValue("Api:RaffleApi:BaseUrl");
        }

        protected string BaseUrl { get; }

        private string GetAuthorizationToken()
        {
            string clientId = Environment.GetEnvironmentVariable(Variables.GetValue("Api:BasicClient:ClientIdEnvVarKey"))!;
            string clientSecret = Environment.GetEnvironmentVariable(Variables.GetValue("Api:BasicClient:ClientSecretEnvVarKey"))!;
            string issuer = Variables.GetValue("Api:BasicClient:Issuer");

            var client = new RestClient();
            var request = new RestRequest($"{issuer}/v1/token");

            request.AddHeader("content-type", "application/x-www-form-urlencoded");
            request.AddHeader("accept", "application/json");
            request.AddHeader("cache-control", "no-cache");

            byte[] credentials = Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}");
            string encodeString = Convert.ToBase64String(credentials);

            request.AddHeader("Authorization", $"Basic {encodeString}");

            request.AddParameter("grant_type", "client_credentials");
            request.AddParameter("scope", "raffleapi");

            var response = client.ExecutePost<AccessTokenResponse>(request);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception($"Failed to retrieve access token. Status code: {response.StatusCode}, Content: {response.Content}");
            }

            return response.Data.Access_Token;
        }

        protected RestResponse<T> Post<T>(string path, object data)
            where T : notnull
        {
            string token = GetAuthorizationToken();
            var client = new RestClient();

            var request = new RestRequest($"{BaseUrl}/{path}");

            request.AddHeader("Accepts", "application/json");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", $"Bearer {token}");

            request.AddJsonBody(data);

            return client.ExecutePost<T>(request)!;
        }

        protected RestResponse<T> Put<T>(string path, object data)
            where T : notnull
        {
            string token = GetAuthorizationToken();
            var client = new RestClient();

            var request = new RestRequest($"{BaseUrl}/{path}");

            request.AddHeader("Accepts", "application/json");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", $"Bearer {token}");

            request.AddJsonBody(data);

            return client.ExecutePut<T>(request)!;
        }

        protected RestResponse<T> Patch<T>(string path, object data)
            where T : notnull
        {
            string token = GetAuthorizationToken();
            var client = new RestClient();

            var request = new RestRequest($"{BaseUrl}/{path}");

            request.AddHeader("Accepts", "application/json");
            request.AddHeader("Content-Type", "application/json-patch+json");
            request.AddHeader("Authorization", $"Bearer {token}");

            request.AddJsonBody(data);

            return client.ExecutePatch<T>(request)!;
        }

        protected RestResponse<T> Get<T>(string path, Dictionary<string, string>? queryParameters = null)
            where T : notnull
        {
            string token = GetAuthorizationToken();
            var client = new RestClient();
            var request = new RestRequest($"{BaseUrl}/{path}");
            request.AddHeader("Authorization", $"Bearer {token}");

            if (queryParameters != null)
            {
                foreach (var param in queryParameters)
                {
                    request.AddQueryParameter(param.Key, param.Value);
                }
            }

            return client.ExecuteGet<T>(request)!;
        }
    }
}
