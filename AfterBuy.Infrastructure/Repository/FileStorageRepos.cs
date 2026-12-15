using AfterBuy.App.Interfaces;
using AfterBuy.Domain.Entities;
using AfterBuy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AfterBuy.App.Exceptions;

namespace AfterBuy.Infrastructure.Repository
{
    public class FileStorageRepos : IFileStorageRepos
    {
        private readonly string storageRoot = "C:\\Users\\david\\Documents\\CV\\AfterBuy\\Storage";
        private readonly AfterBuyDbContext _dbContext;
        public FileStorageRepos(AfterBuyDbContext dbCont)
        {
            _dbContext = dbCont;
        }
        public async Task<string> SaveAsync(Stream stream, string extension, CancellationToken cancellationTkn = default)
        {
            string storageKey = Guid.NewGuid().ToString() + $".{extension}";
            
            string directory = Path.Combine(storageRoot, "receipts");
            Directory.CreateDirectory(directory);

            string filePath = Path.Combine(directory, storageKey);

            await using FileStream fileStream = new(filePath, FileMode.CreateNew, FileAccess.Write);
            await stream.CopyToAsync(fileStream, cancellationTkn);

            return $"receipts/{storageKey}";
        }

        public void DeleteFile(string storageKey)
        {
            ValidateStorageKey(storageKey);
            File.Delete(Path.Combine(storageRoot, storageKey));
        }
        public Stream OpenReadStream(string storageKey, CancellationToken cancelTkn = default)
        {
            ValidateStorageKey(storageKey);
            string path = Path.Combine(storageRoot, storageKey);
            if (!File.Exists(path))
            {
                throw new NotFoundException("The file wasn't found");
            }
            FileStream stream = new(path, FileMode.Open, FileAccess.Read);
            return stream;
        }
        public void ValidateStorageKey(string storageKey)
        {
            string[] splitted = storageKey.Split('/');

            if (splitted.Length != 2 || splitted[0] != "receipts")
            {
                throw new BadRequestException("Wrong storageKey format");
            }

            string[] fileName = splitted[1].Split('.');

            if (fileName.Length != 2 ||
                !Guid.TryParse(fileName[0], out _) ||
                fileName[1] is not ("jpg" or "png" or "webp"))
            {
                throw new BadRequestException("Wrong storageKey format");
            }
        }
    }
}
