using KASHOP.BLL.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public interface IFileService
    {
        Task<Result<string?>> UploadAsync(IFormFile file, CancellationToken cancellationToken = default);
        void Delete(string filename);
    }
}
