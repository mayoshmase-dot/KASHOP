using KASHOP.DAL.Data;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IGenericRepository<Category> _categories ;
        private IGenericRepository<Product> _products;
        private IGenericRepository<RefreshToken> _refreshToken;


        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> SaveChangeAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        public IGenericRepository <Category> Categories
        {
            get
            {
                if (_categories is null)
                {
                    _categories = new GenericRepository<Category>(_context);
                }
                return _categories;
            
            }
        }
        public IGenericRepository<Product> Products
        {
            get
            {
                if (_products is null)
                {
                    _products = new GenericRepository<Product>(_context);
                }
                return _products;

            }
        }

        public IGenericRepository<RefreshToken> refreshToken
        {
            get
            {
                if (_refreshToken is null)
                {
                    _refreshToken = new GenericRepository<RefreshToken>(_context);
                }
                return _refreshToken;

            }
        }
    }
}
