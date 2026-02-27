using Chipsoft.Assignments.EPDConsole.DAL;
using Microsoft.EntityFrameworkCore;

public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly EPDDbContext _ctx;
    protected readonly DbSet<T> _dbSet;

    public BaseRepository(EPDDbContext ctx)
    {
        _ctx = ctx;
        _dbSet = ctx.Set<T>();
    }

    public void Create(T entity)
    {
        _dbSet.Add(entity);
        _ctx.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = _dbSet.Find(id);
        if (entity == null) return;

        _dbSet.Remove(entity);
        _ctx.SaveChanges();
    }

    public IEnumerable<T> ReadAll()
    {
        return _dbSet.ToList();
    }

    public T Read(int id)
    {
        return _dbSet.Find(id) ?? throw new InvalidOperationException($"Entiteit met id {id} niet gevonden");
    }
}