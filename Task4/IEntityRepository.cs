namespace GenericClass;

public interface IEntityRepository<T>
    where T : IEntity
{
    void Add(T item);

    T? FindById(int id);

    IReadOnlyList<T> GetAll();

    bool Remove(int id);
}
