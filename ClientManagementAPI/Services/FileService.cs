using AutoMapper;
using ClientManagementAPI.Data;
using ClientManagementAPI.Interfaces;
using ClientManagementAPI.Model;

namespace ClientManagementAPI.Services
{
    public class FileService : IFileService
    {
        private readonly string _uploadsFolder;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public FileService(IWebHostEnvironment environment, ApplicationDbContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            _uploadsFolder = Path.Combine(environment.ContentRootPath, "UploadedFiles");
            Directory.CreateDirectory(_uploadsFolder);

        }
        public async Task<string> SaveFileAsync(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName);
            string fileName = $"{Guid.NewGuid()}{extension}";
            string filePath = GetFilePath(fileName);

            using (var stream = new FileStream(filePath, FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            var metadatafile = new FileMetadata
            {
                OriginalFileName = file.FileName,
                StoredFileName = fileName,
                FilePath = filePath,
                ContentType = file.ContentType,
                FileSize = file.Length,
                UploadedAt = DateTime.UtcNow
            };

            _context.Files.Add(metadatafile);

            await _context.SaveChangesAsync();

            return fileName;
        }

        public bool DeleteFile(string fileName)
        {
            string filePath = GetFilePath(fileName);
            if (!File.Exists(filePath))
            {
                return false;
            }
            File.Delete(filePath);
            return true;
        }

        public string GetFilePath(string fileName)
        {
            return Path.Combine(_uploadsFolder, Path.GetFileName(fileName));
        }
    }
}
