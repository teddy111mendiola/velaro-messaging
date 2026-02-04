using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Velaro.Shared;

namespace Velaro.Messaging.Services
{


    public class BlobStorageService
    {
        public async Task<Uri> UploadAttachmentAsync(string blobName, Stream content)
        {
            var container = await GetContainerAsync("attachments", PublicAccessType.Blob, "General");
            var blobClient = container.GetBlobClient(blobName);
            await blobClient.UploadAsync(content, true);
            return blobClient.Uri;
        }

        public async Task DeleteAttachmentAsync(string blobName)
        {
            var container = await GetContainerAsync("attachments", PublicAccessType.Blob, "General");
            var blobClient = container.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<Uri> UploadPublicAsync(string blobName, Stream content)
        {
            var container = await GetContainerAsync("messaging-public", PublicAccessType.Blob, "General");
            var blobClient = container.GetBlobClient(blobName);
            await blobClient.UploadAsync(content, true);
            return blobClient.Uri;
        }

        public async Task DeletePublicAsync(string blobName)
        {
            var container = await GetContainerAsync("messaging-public", PublicAccessType.Blob, "General");
            var blobClient = container.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<Uri> UploadPrivateAsync(string blobName, Stream content)
        {
            var container = await GetContainerAsync("messaging-private", PublicAccessType.None, "General");
            var blobClient = container.GetBlobClient(blobName);
            await blobClient.UploadAsync(content, true);
            return blobClient.Uri;
        }

        public async Task DeletePrivateAsync(string blobName)
        {
            var container = await GetContainerAsync("messaging-private", PublicAccessType.None, "General");
            var blobClient = container.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }
        
        public async Task<Uri> UploadAiTrainingAsync(string blobName, Stream content)
        {
            var container = await GetContainerAsync("ai-training", PublicAccessType.Blob, "AI");
            var blobClient = container.GetBlobClient(blobName);
            await blobClient.UploadAsync(content, true);
            return blobClient.Uri;
        }

        public async Task DeleteAiTrainingAsync(string blobName)
        {
            var container = await GetContainerAsync("ai-training", PublicAccessType.Blob, "AI");
            var blobClient = container.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }

        public async Task<BlobContainerClient> GetContainerAsync(string containerName,
            PublicAccessType accessType, string fileType)
        {
            var connectionString = AppSettings.FileStorageConnectionString;
            if (connectionString == "UseDevelopmentStorage=true" && fileType == "AI")
            {
                connectionString = AppSettings.AiDataSourceConnectionString;
            }
            var blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(accessType);
            return containerClient;
        }
    }
}
