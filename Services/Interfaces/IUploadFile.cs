namespace UploadFile.Services.Interfaces
{
    public interface IUploadFile
    {
        Task<object> UploadAsync(IFormFile fromFile);

        Task<object> DownloadAsync(Guid id);
    }
}
