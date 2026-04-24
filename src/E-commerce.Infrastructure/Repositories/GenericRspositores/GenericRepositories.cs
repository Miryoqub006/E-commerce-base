using E_commerce.Application.Exeptions;
using E_commerce.Domain.Interfaces.IGenericRepositories;
using E_commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace E_commerce.Infrastructure.Repositories.GenericRspositores;

public class GenericRepositories<T>(AppDbContext _context) : IGenericRepository<T> where T : class
{


    public async Task<int> AddAsync(T entity)
    {
        var entry = await  _context.Set<T>().AddAsync(entity);
        return await _context.SaveChangesAsync();
    }
    public async Task<int> DeleteAsync(Guid id)
    {
        var entry = await _context.Set<T>().FindAsync(id);
        _context.Set<T>().Remove(entry);
        return await _context.SaveChangesAsync();

    }
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().AsNoTracking().ToListAsync();
    }
    public async Task<T> GetByIdAsync(Guid id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        
        return entity;
    }
    public async Task<int> UpdateAsync(T entity)
    {
        _ = _context.Set<T>().Update(entity);
        return await _context.SaveChangesAsync();
    }
}
