using Azure.Identity;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using Microsoft.AspNetCore.Http;
using System.IO.Compression;

namespace Dotnethub_BussinessLayer.Services
{
    public class AzureBlobService : IAzureBlobService
    {
        public async Task<BlobServiceClient> GetBlobServiceClient(string accountName)
        {
            BlobServiceClient client = new ( 
                new Uri($"https://{accountName}.blob.core.windows.net"), 
                new DefaultAzureCredential()
            );

            return client;
        }
        public static async Task UploadFromFilrAsync(BlobContainerClient containerClient, string localFilePath)
        {
            string fileName = Path.GetFileName(localFilePath);
            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            await blobClient.UploadAsync(localFilePath, true);
        }

        public static async Task UploadFromStreamAsync(BlobContainerClient containerClient, string localFilePath)
        {
            string fileName = Path.GetFileName(localFilePath);
            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            FileStream fileStream = File.OpenRead(localFilePath);
            await blobClient.UploadAsync(fileStream, true);
            fileStream.Close();
        }
        public static async Task UploadFromBinaryDataAsync(BlobContainerClient containerClient, string localFilePath)
        {
            string fileName = Path.GetFileName(localFilePath);
            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            FileStream fileStream = File.OpenRead(localFilePath);
            BinaryReader reader = new BinaryReader(fileStream);

            byte[] buffer = new byte[fileStream.Length];
            reader.Read(buffer, 0, buffer.Length);
            BinaryData binaryData = new BinaryData(buffer);

            await blobClient.UploadAsync(binaryData, true);

            fileStream.Close();
        }
        public static async Task UploadFromStringAsync(BlobContainerClient containerClient, string blobName)
        {
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            string blobContents = "Sample blob data";

            await blobClient.UploadAsync(BinaryData.FromString(blobContents), overwrite: true);
        }
        public static async Task UploadToStreamAsync(BlobContainerClient containerClient, string localDirectoryPath)
        {
            string zipFileName = Path.GetFileName(
                Path.GetDirectoryName(localDirectoryPath)) + ".zip";

            BlockBlobClient blockBlobClient = containerClient.GetBlockBlobClient(zipFileName);

            using (Stream stream = await blockBlobClient.OpenWriteAsync(true))
            {
                using (ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: false))
                {
                    foreach (var fileName in Directory.EnumerateFiles(localDirectoryPath))
                    {
                        using (var fileStream = File.OpenRead(fileName))
                        {
                            var entry = zip.CreateEntry(
                                Path.GetFileName(fileName), CompressionLevel.Optimal);
                            using (var innerFile = entry.Open())
                            {
                                await fileStream.CopyToAsync(innerFile);
                            }
                        }
                    }
                }
            }
        }
        public static async Task UploadWithTransferOptionsAsync(BlobContainerClient containerClient, string localFilePath)
        {
            string fileName = Path.GetFileName(localFilePath);
            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            var transferOptions = new StorageTransferOptions
            {
                // Set the maximum number of parallel transfer workers
                MaximumConcurrency = 2,

                // Set the initial transfer length to 8 MiB
                InitialTransferSize = 8 * 1024 * 1024,

                // Set the maximum length of a transfer to 4 MiB
                MaximumTransferSize = 4 * 1024 * 1024
            };

            var uploadOptions = new BlobUploadOptions()
            {
                TransferOptions = transferOptions
            };

            FileStream fileStream = File.OpenRead(localFilePath);
            await blobClient.UploadAsync(fileStream, uploadOptions);
            fileStream.Close();
        }
    }
}