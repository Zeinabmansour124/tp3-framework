using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace projetTP.Repositories
{
public class GenericRepository<T,Tcontext>  : IGenericRepository<T> 
where T : class 
where Tcontext : DbContext
{
    protected readonly Tcontext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(Tcontext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()=> await _dbSet.ToListAsync();
    public async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _dbSet.Where(predicate).ToListAsync();
    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
    public void Update(T entity) => _dbSet.Update(entity);
    public void Remove(T entity) => _dbSet.Remove(entity);
    public IQueryable<T> Query() => _dbSet.AsQueryable();
    public async Task<(bool Success, string Message)> SaveChangesAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            return (true, "Changes saved successfully.");
        }
        catch (DbUpdateException ex)
        {
            // Log the exception (ex) here if needed
            return (false, $"An error occurred while saving changes: {ex.Message}");
        }
    }
    
}}