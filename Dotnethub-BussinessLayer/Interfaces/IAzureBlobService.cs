using Azure.Storage.Blobs;

namespace Dotnethub_BussinessLayer.Interfaces
{
    public interface IAzureBlobService
    {
        Task<BlobServiceClient> GetBlobServiceClient(string accountName);
    }
}
