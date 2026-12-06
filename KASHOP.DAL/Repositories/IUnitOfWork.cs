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
        Task <int> SaveChangeAsync(CancellationToken cancellationToken = default);
    }
}
