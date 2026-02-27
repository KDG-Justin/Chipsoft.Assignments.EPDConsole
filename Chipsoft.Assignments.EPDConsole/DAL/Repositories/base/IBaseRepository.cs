public interface IBaseRepository<T>
{
    void Create(T entity);
    void Delete(int id);
    IEnumerable<T> ReadAll();
    T Read(int id);
}