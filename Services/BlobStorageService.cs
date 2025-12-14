using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Lesson_Final_Azure.Services
{
    public class BlobStorageService
    {
        private readonly BlobContainerClient _container;

        public BlobStorageService()
        {
            

            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException("BLOB_CONNECTION_STRING не задан.");

            _container = new BlobContainerClient(cs, containerName);
            _container.CreateIfNotExists();
        }

        public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType)
        {
            fileStream.Position = 0;

            var blob = _container.GetBlobClient(fileName);
            await blob.UploadAsync(fileStream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            });

            return blob.Uri.ToString();
        }
    }
}
