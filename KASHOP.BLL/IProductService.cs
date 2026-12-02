using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL
{
    public interface IProductService
    {
        Task<Result<bool>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default);
        Task<Result<List<ProductResponse>>> GetAllAsync (CancellationToken cancellationToken = default);
    }
}
