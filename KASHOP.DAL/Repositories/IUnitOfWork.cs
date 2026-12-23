using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Repositories
{
    public interface IUnitOfWork
    {
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Product> Products { get; }
        IGenericRepository<RefreshToken> refreshToken { get; }

        Task<int> SaveChangeAsync(CancellationToken cancellationToken = default);
    }
}
