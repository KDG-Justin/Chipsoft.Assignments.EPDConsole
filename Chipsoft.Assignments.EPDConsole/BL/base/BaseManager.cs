public class BaseManager<T> : IBaseManager<T>
{
    protected readonly IBaseRepository<T> _repo;

    protected BaseManager(IBaseRepository<T> repo)
    {
        _repo = repo;
    }

    public IEnumerable<T> GetAll()
    {
        return _repo.ReadAll();
    }

    public T Get(int id)
    {
        try
        {
            return _repo.Read(id);
        }
        catch (InvalidOperationException ex)
        {
            throw new DomainException(ex.Message);
        }
    }

    public void Remove(int id)
    {
        try
        {
            _repo.Delete(id);
        }
        catch (InvalidOperationException ex)
        {
            throw new DomainException(ex.Message);
        }
    }
}