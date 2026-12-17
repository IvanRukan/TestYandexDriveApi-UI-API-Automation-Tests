using Aquality.Selenium.Browsers;
using RestSharp;
using TestYandexApi.Framework.Constants;
using TestYandexApi.YandexDriveTests.Constants;

namespace TestYandexApi.Framework.Utils
{
    public abstract class ApiClient
    {
        private const char UrlSeparator = '/';
        private readonly RestClient restClient;

        protected ApiClient(string baseUrl)
        {
            var cleanedUrl = baseUrl.TrimEnd(UrlSeparator);
            restClient = new RestClient($"{cleanedUrl}{UrlSeparator}");
        }

        protected async Task<RestResponse> GetRawAsync(string endpoint, params (string key, string value)[] queryParams)
        {
            var relativePath = endpoint.TrimStart(UrlSeparator);
            AqualityServices.Logger.Info($"GET {relativePath}");
            var request = new RestRequest(relativePath, Method.Get);
            request.AddHeader(KnownHeaders.Accept, ContentTypes.Json);
            AddQueryParameters(request, queryParams);
            var response = await restClient.ExecuteAsync(request);
            AqualityServices.Logger.Info($"Response status: {(int)response.StatusCode} {response.StatusCode}");
            return response;
        }

        protected async Task<RestResponse> PostRawAsync(string endpoint, params (string key, string value)[] queryParams)
        {
            var relativePath = endpoint.TrimStart(UrlSeparator);
            var request = new RestRequest(relativePath, Method.Post);
            request.AddHeader(KnownHeaders.Accept, ContentTypes.Json);
            AddQueryParameters(request, queryParams);
            var response = await restClient.ExecuteAsync(request);
            AqualityServices.Logger.Info($"POST {relativePath} -> {(int)response.StatusCode}");
            return response;
        }

        protected void SetAuthToken(string token)
        {
            restClient.AddDefaultHeader(KnownHeaders.Authorization, $"{HttpConstants.AuthScheme} {token}");
        }

        protected async Task<RestResponse> PutFileAsync(string url, byte[] content, string contentType)
        {
            var request = new RestRequest(url, Method.Put);
            request.AddHeader(KnownHeaders.ContentType, contentType);
            request.AddHeader(KnownHeaders.ContentLength, content.Length.ToString());
            request.AddBody(content, ContentType.Binary);
            var response = await restClient.ExecuteAsync(request);
            AqualityServices.Logger.Info($"PUT {url} -> {(int)response.StatusCode}");
            return response;
        }

        protected async Task<RestResponse> DeleteRawAsync(string endpoint, params (string key, string value)[] queryParams)
        {
            var relativePath = endpoint.TrimStart(UrlSeparator);
            var request = new RestRequest(relativePath, Method.Delete);
            request.AddHeader(KnownHeaders.Accept, ContentTypes.Json);
            AddQueryParameters(request, queryParams);
            var response = await restClient.ExecuteAsync(request);
            AqualityServices.Logger.Info($"DELETE {relativePath} -> {(int)response.StatusCode}");
            return response;
        }

        protected async Task<RestResponse> PutRawAsync(string endpoint, params (string key, string value)[] queryParams)
        {
            var relativePath = endpoint.TrimStart(UrlSeparator);
            var request = new RestRequest(relativePath, Method.Put);
            request.AddHeader(KnownHeaders.Accept, ContentTypes.Json);
            AddQueryParameters(request, queryParams);
            var response = await restClient.ExecuteAsync(request);
            AqualityServices.Logger.Info($"PUT {relativePath} -> {(int)response.StatusCode}");
            return response;
        }

        private static void AddQueryParameters(RestRequest request, params (string key, string value)[] queryParams)
        {
            if (queryParams == null || queryParams.Length == 0)
            {
                return;
            }

            foreach (var (key, value) in queryParams)
            {
                request.AddQueryParameter(key, value ?? string.Empty);
            }
        }
    }
}
