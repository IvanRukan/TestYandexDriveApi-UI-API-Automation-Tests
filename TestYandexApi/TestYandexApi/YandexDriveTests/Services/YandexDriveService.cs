using Aquality.Selenium.Browsers;
using RestSharp;
using System.Text;
using System.Text.Json;
using TestYandexApi.Framework.Utils;
using TestYandexApi.YandexDriveTests.Constants;

namespace TestYandexApi.YandexDriveTests.Services
{
    public class YandexDriveService : ApiClient
    {
        public YandexDriveService(string oauthToken) : base(Configuration.ProjectConfig.BaseUrlApi)
        {
            SetAuthToken(oauthToken);
        }

        private async Task<string> GetUploadUrlAsync(string remotePath)
        {
            AqualityServices.Logger.Info($"Getting upload URL for remote path: {remotePath}");
            var uploadUrl = await GetHrefFromEndpointAsync(
                ApiEndpoints.Upload,
                (QueryParametersNames.PathParam, remotePath),
                (QueryParametersNames.OverwriteParam, QueryParametersValues.OverwriteValue));
            AqualityServices.Logger.Info($"Upload URL obtained: {uploadUrl}");
            return uploadUrl;
        }

        public async Task<string> GetFileDownloadUrlAsync(string remotePath)
        {
            AqualityServices.Logger.Info($"Getting download URL for remote path: {remotePath}");
            var downloadUrl = await GetHrefFromEndpointAsync(
                ApiEndpoints.Download,
                (QueryParametersNames.PathParam, remotePath));
            AqualityServices.Logger.Info($"Download URL obtained: {downloadUrl}");
            return downloadUrl;
        }

        public async Task<RestResponse> UploadTextFileAsync(string remotePath, string content)
        {
            AqualityServices.Logger.Info($"Uploading text file to {remotePath}");
            var uploadUrl = await GetUploadUrlAsync(remotePath);
            var contentBytes = Encoding.UTF8.GetBytes(content);
            var response = await PutFileAsync(uploadUrl, contentBytes, ContentTypes.Text);
            AqualityServices.Logger.Info($"Upload text file response: {(int)response.StatusCode} {response.StatusCode}");
            return response;
        }

        public async Task<RestResponse> RenameFileAsync(string oldPath, string newPath)
        {
            AqualityServices.Logger.Info($"Renaming file from {oldPath} to {newPath}");
            var response = await PostRawAsync(
                ApiEndpoints.Move,
                (QueryParametersNames.FromParam, oldPath),
                (QueryParametersNames.PathParam, newPath),
                (QueryParametersNames.OverwriteParam, QueryParametersValues.OverwriteValue));
            AqualityServices.Logger.Info($"Rename response: {(int)response.StatusCode} {response.StatusCode}");
            return response;
        }

        public async Task<RestResponse> UploadImageFileAsync(string remotePath, byte[] imageBytes)
        {
            AqualityServices.Logger.Info($"Uploading image file to {remotePath}");
            var uploadUrl = await GetUploadUrlAsync(remotePath);
            var response = await PutFileAsync(uploadUrl, imageBytes, ContentTypes.Image);
            AqualityServices.Logger.Info($"Upload image response: {(int)response.StatusCode} {response.StatusCode}");
            return response;
        }

        public async Task<byte[]> DownloadFileAsBytesAsync(string remotePath)
        {
            AqualityServices.Logger.Info($"Downloading file as bytes from {remotePath}");
            var downloadUrl = await GetFileDownloadUrlAsync(remotePath);
            var response = await GetRawAsync(downloadUrl);
            return response.RawBytes ?? Array.Empty<byte>();
        }

        public async Task<bool> IsFileInTrashAsync(string fileNameOnly)
        {
            AqualityServices.Logger.Info($"Checking if file '{fileNameOnly}' is in trash");
            var response = await GetRawAsync(
                ApiEndpoints.TrashResources,
                (QueryParametersNames.FieldsParam, QueryParametersValues.TrashLimitValue.ToString()));

            if (!response.IsSuccessful)
            {
                return false;
            }

            var json = response.Content ?? string.Empty;
            var isInTrash = json.Contains($"\"name\":\"{fileNameOnly}\"");
            AqualityServices.Logger.Info($"Is file '{fileNameOnly}' in trash: {isInTrash}");
            return isInTrash;
        }

        public bool WaitUntilFileInTrash(string fileNameOnly)
        {
            AqualityServices.Logger.Info($"Waiting for file {fileNameOnly} to appear in trash...");
            var result = AqualityServices.ConditionalWait.WaitFor(driver =>
            {
                var isInTrash = IsFileInTrashAsync(fileNameOnly).GetAwaiter().GetResult();
                return isInTrash ? (object)true : null;
            }, message: $"File {fileNameOnly} didn't appear in trash");

            var appeared = result != null;
            AqualityServices.Logger.Info($"File {fileNameOnly} appeared in trash: {appeared}");
            return appeared;
        }

        public async Task<RestResponse> RestoreFileByNameAsync(string fileName)
        {
            AqualityServices.Logger.Info($"Restoring file by name from trash: {fileName}");
            var listResponse = await GetRawAsync(
                ApiEndpoints.TrashResources,
                (QueryParametersNames.FieldsParam, QueryParametersValues.TrashLimitValue.ToString()));
            var json = listResponse.Content ?? string.Empty;

            using var document = JsonDocument.Parse(json);

            if (!document.RootElement.TryGetProperty(TrashResuorcesProperties.Embedded, out var embedded))
            {
                throw new Exception($"Response does not contain property {TrashResuorcesProperties.Embedded}. Trash might be empty or the request failed.");
            }

            var items = embedded.GetProperty(TrashResuorcesProperties.Items).EnumerateArray();
            var targetFile = items.FirstOrDefault(item =>
                item.GetProperty(TrashResuorcesProperties.Name).GetString() == fileName);

            if (targetFile.ValueKind == JsonValueKind.Undefined)
            {
                throw new Exception($"File {fileName} was not found in trash items.");
            }

            var actualTrashPath = targetFile.GetProperty(TrashResuorcesProperties.Path).GetString();
            AqualityServices.Logger.Info($"Restoring file using path: {actualTrashPath}");
            var restoreResponse = await PutRawAsync(
                ApiEndpoints.Restore,
                (QueryParametersNames.PathParam, actualTrashPath));
            AqualityServices.Logger.Info($"Restore response: {(int)restoreResponse.StatusCode} {restoreResponse.StatusCode}");
            return restoreResponse;
        }

        public async Task<RestResponse> PermanentlyDeleteFileAsync(string remotePath)
        {
            AqualityServices.Logger.Info($"Permanently deleting file: {remotePath}");
            var response = await DeleteRawAsync(
                ApiEndpoints.Resources,
                (QueryParametersNames.PathParam, remotePath),
                (QueryParametersNames.PermanentDeleteParam, QueryParametersValues.PermanentDeleteValue));
            AqualityServices.Logger.Info($"Delete response: {(int)response.StatusCode} {response.StatusCode}");
            return response;
        }

        private async Task<string> GetHrefFromEndpointAsync(string endpoint, params (string key, string value)[] queryParams)
        {
            var response = await GetRawAsync(endpoint, queryParams);
            var json = response.Content ?? string.Empty;
            using var document = JsonDocument.Parse(json);
            return document.RootElement.GetProperty(HtmlAttributes.Link).GetString();
        }
    }
}
