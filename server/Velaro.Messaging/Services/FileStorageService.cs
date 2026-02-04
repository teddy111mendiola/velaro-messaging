using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using NLog.Filters;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared;

namespace Velaro.Messaging.Services
{
    public interface IFileStorageService
    {
        public Task<List<UploadedFile>> GetAsync(int siteId, string type);
        public Task<UploadedFile> UploadAsync(int siteId, string fileName, Stream stream, string type);
        public Task DeleteAsync(int siteId, long id);
        public Task<T> GetJsonFromBlobAsync<T>(string containerName, string fileName);
        public Task<string> GetUniqueFileNameAsync(string baseFileName, string extension, int siteId);
    }

    public class FileStorageService(MessagingContext context, BlobStorageService storageService)
        : IFileStorageService
    {
        public async Task<List<UploadedFile>> GetAsync(int siteId, string type)
        {
            if (type == "AI")
            {
                return await context.UploadedFiles.Where(x => x.SiteId == siteId)
                    .Where(x => x.StorageType == "AI")
                    .ToListAsync();
            }
            if (type == "General")
            {
                return await context.UploadedFiles.Where(x => x.SiteId == siteId)
                    .Where(x => x.StorageType == "General")
                    .ToListAsync();
            }

            return await context.UploadedFiles.Where(x => x.SiteId == siteId)
                .ToListAsync();
        }

        public async Task<UploadedFile> UploadAsync(int siteId, string fileName, Stream content, string type)
        {
            Uri uri;
            if (type == "AI")
            {
                uri = await storageService.UploadAiTrainingAsync(AiTrainingPath(siteId, fileName), content);
            }
            else
            {
                uri = await storageService.UploadPublicAsync(Path(siteId, fileName), content);
            }
            var file = new UploadedFile
            {
                SiteId = siteId,
                FileName = fileName,
                Url = uri.AbsoluteUri,
                FileLength = content.Length,
                StorageType = type == "General" ? FileType.General : FileType.AI
            };
            await context.UploadedFiles.AddAsync(file);
            await context.SaveChangesAsync();
            return file;
        }

        public async Task DeleteAsync(int siteId, long id)
        {
            var file = await context.UploadedFiles.FirstOrDefaultAsync(x => x.SiteId == siteId && x.Id == id);
            if (file == null)
            {
                throw new Exception("Uploaded file not found");
            }

            if (file.StorageType == "AI")
            {
                await storageService.DeleteAiTrainingAsync(AiTrainingPath(siteId, file.FileName));
            }
            else
            {
                await storageService.DeletePublicAsync(Path(siteId, file.FileName));
            }
            context.Remove(file);
            await context.SaveChangesAsync();
        }
        
        public async Task<T> GetJsonFromBlobAsync<T>(string containerName, string fileName)
        {
            try
            {
                var blobServiceClient = new BlobServiceClient(AppSettings.AiDataSourceConnectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                var blobClient = containerClient.GetBlobClient(fileName);

                if (!await blobClient.ExistsAsync())
                {
                    throw new FileNotFoundException($"JSON file '{fileName}' not found in container '{containerName}'");
                }

                var response = await blobClient.DownloadAsync();
                using var streamReader = new StreamReader(response.Value.Content);
                var jsonContent = await streamReader.ReadToEndAsync();

                return JsonSerializer.Deserialize<T>(jsonContent);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving JSON from blob: {ex.Message}", ex);
            }
        }
        
        public async Task<string> GetUniqueFileNameAsync(string baseFileName, string extension, int siteId)
        {
            var fileName = baseFileName + extension;
            var counter = 1;
            var fileList = await GetAsync(siteId, fileName);

            // Check if file exists and increment counter until we find a unique name
            while (fileList.Any(x => x.FileName == fileName))
            {
                fileName = $"{baseFileName}_{counter}{extension}";
                counter++;
            }

            return fileName;
        }

        private string Path(int siteId, string fileName)
        {
            return $"tenant/{siteId}/storage/{fileName}";
        }

        private string AiTrainingPath(int siteId, string fileName)
        {
            if (AppSettings.FileStorageConnectionString == "UseDevelopmentStorage=true")
            {
                return $"{Environment.MachineName}/{siteId}/ai-upload/{fileName}";
            }
            return $"{siteId}/ai-upload/{fileName}";
        }
    }
}