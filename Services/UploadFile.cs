using Microsoft.EntityFrameworkCore;
using UploadFile.Models;
using UploadFile.Services.Interfaces;

namespace UploadFile.Services
{
    public class UploadFiles : IUploadFile
    {
        private readonly FileStoreContext _context;

        private readonly MemoryStream _Stream;

        public UploadFiles(FileStoreContext context, MemoryStream stream)
        {
            _context = context;
            _Stream = stream;
        }

        public async Task<object> DownloadAsync(Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);

                if (file is null)
                {
                    return new { message = "Sikertelen lekérés" };
                }
                return new { message = "Sikeres lekérés" };
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }

        public async Task<object> UploadAsync(IFormFile fromFile)
        {
            try
            {
                if (fromFile != null || fromFile.Length != 0)
                {
                    await fromFile.CopyToAsync(_Stream);

                    var file = new UploadFile.Models.File
                    {
                        Id = Guid.NewGuid(),
                        FileData = _Stream.ToArray(),
                        FileName = fromFile.FileName,
                        ContenType = fromFile.ContentType,
                        RegTime = DateTime.Now,
                    };

                    await _context.Files.AddAsync(file);
                    await _context.SaveChangesAsync();

                    return new { message = "Sikeres feltöltése" };
                }
                return new { message = "Sikertelen feltöltése" };
            }

            catch (Exception ex)
            {
                return new { message = ex.Message, innerterror = ex.InnerException.Message };
            }
        }
    }
}
