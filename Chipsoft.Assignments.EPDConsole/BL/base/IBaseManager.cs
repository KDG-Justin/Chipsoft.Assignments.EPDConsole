public interface IBaseManager<T>
{
    IEnumerable<T> GetAll();
    T Get(int id);
    void Remove(int id);
}