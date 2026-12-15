using AfterBuy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AfterBuy.App.Interfaces
{
    public interface IFileStorageRepos
    {
        Task<string> SaveAsync(Stream stream,  string extension, CancellationToken cancellationTkn = default);
        void DeleteFile(string storageKey);
        Stream OpenReadStream(string storageKey, CancellationToken cancelTkn = default);
        void ValidateStorageKey(string storageKey);
    }
}
