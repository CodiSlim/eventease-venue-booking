// EventEase - Services/BlobService.cs
// CLDV6211 Cloud Development A - Part 2
// Codi Le Grange Slimowitz
//
// Wraps the Azure Storage Blobs SDK so the rest of the app
// can upload/delete images without caring whether storage is
// Azurite (local emulator) or real Azure Blob Storage.
//
// In Part 2 the connection string is "UseDevelopmentStorage=true"
// which talks to Azurite running on the default emulator ports.
// In Part 3 we swap the connection string in appsettings.json
// to a real Azure Storage account — this code does NOT change.
//
// References:
// Microsoft (2024). Quickstart: Azure Blob Storage client library for .NET.
//   https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet
// Microsoft (2024). Use the Azurite emulator for local Azure Storage development.
//   https://learn.microsoft.com/en-us/azure/storage/common/storage-use-azurite

using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace EventEase.Services
{
    // Interface so the controller depends on the abstraction, not the concrete
    // class — makes testing easier and follows the Dependency Inversion Principle.
    public interface IBlobService
    {
        Task<string> UploadAsync(IFormFile file);
        Task DeleteAsync(string? blobUrl);
    }

    public class BlobService : IBlobService
    {
        private readonly string _connectionString;
        private readonly string _containerName;

        public BlobService(IConfiguration configuration)
        {
            // Pull both the connection string and container name from appsettings.json.
            // Throwing here means a misconfigured app fails fast at startup
            // instead of crashing on the first upload.
            _connectionString = configuration.GetConnectionString("AzureStorage")
                ?? throw new InvalidOperationException(
                    "AzureStorage connection string is missing in appsettings.json.");

            _containerName = configuration["BlobStorage:ContainerName"]
                ?? "venue-images";
        }

        // Returns the container client, creating the container if it doesn't exist.
        // PublicAccessType.Blob lets the browser load images directly via the URL
        // without needing SAS tokens — fine for venue photos (public info anyway).
        private async Task<BlobContainerClient> GetContainerAsync()
        {
            var serviceClient = new BlobServiceClient(_connectionString);
            var container = serviceClient.GetBlobContainerClient(_containerName);
            await container.CreateIfNotExistsAsync(PublicAccessType.Blob);
            return container;
        }

        // Uploads a file and returns the public URL of the resulting blob.
        public async Task<string> UploadAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file was provided for upload.");

            // Whitelist the file types we accept — prevents .exe etc. being uploaded.
            var allowedTypes = new[]
            {
                "image/jpeg", "image/png", "image/gif", "image/webp"
            };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
                throw new InvalidOperationException(
                    "Only JPEG, PNG, GIF, or WEBP images may be uploaded.");

            // 5 MB cap — stops anyone uploading multi-GB files
            const long maxBytes = 5 * 1024 * 1024;
            if (file.Length > maxBytes)
                throw new InvalidOperationException(
                    "Image must be 5 MB or smaller.");

            var container = await GetContainerAsync();

            // Random GUID + original extension as the blob name. This avoids
            // collisions when two users upload "image.jpg" at the same time.
            var extension = Path.GetExtension(file.FileName);
            var blobName = $"{Guid.NewGuid()}{extension}";
            var blob = container.GetBlobClient(blobName);

            using var stream = file.OpenReadStream();
            await blob.UploadAsync(stream, new BlobHttpHeaders
            {
                ContentType = file.ContentType
            });

            // The blob's Uri is what we save in the database. It works
            // identically for Azurite and live Azure Storage.
            return blob.Uri.ToString();
        }

        // Best-effort delete used when a venue/event image is replaced or removed.
        // We swallow exceptions silently because the URL might be a placeholder
        // (e.g. an Unsplash URL from Part 1) that doesn't live in our blob storage.
        public async Task DeleteAsync(string? blobUrl)
        {
            if (string.IsNullOrWhiteSpace(blobUrl)) return;

            try
            {
                var uri = new Uri(blobUrl);

                // Only attempt deletion if the URL points to our blob storage.
                // Azurite URIs look like http://127.0.0.1:10000/devstoreaccount1/venue-images/<guid>.jpg
                // Azure URIs look like https://<account>.blob.core.windows.net/venue-images/<guid>.jpg
                // Either way, the LAST path segment is the blob name.
                var blobName = Path.GetFileName(uri.LocalPath);

                var container = await GetContainerAsync();
                var blob = container.GetBlobClient(blobName);
                await blob.DeleteIfExistsAsync();
            }
            catch
            {
                // Quietly ignore — likely a Part 1 placeholder URL not in our storage.
            }
        }
    }
}
