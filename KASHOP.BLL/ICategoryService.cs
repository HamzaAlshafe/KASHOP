using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.DTO.Requests;
using System;
using System.Collections.Generic;
using System.Text;
using KASHOP.BLL.Common;

namespace KASHOP.BLL
{
    public interface ICategoryService
    {
        public Task<Result<List<CategoryResponse>>> GetAllAsync(CancellationToken cancellationToken = default);
        public Task<Result<CategoryResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        public Task<Result<bool>> CreateAsync(CategoryRequest request, CancellationToken cancellationToken = default);
        public Task<Result<bool>> UpdateAsync(CategoryRequest request, int id, CancellationToken cancellationToken = default);
        public Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
