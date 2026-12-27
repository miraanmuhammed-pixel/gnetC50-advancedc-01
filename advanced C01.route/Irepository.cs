namespace advanced_C01.route;

public interface IRepository<T>
{
  //Q6: What is a generic interface? Write IRepository<T>.
  //generic interface defines a contract using a type parameter <T>,
  //allowing classes to implement standard operations (like CRUD) for specific entity types.
  void Add(T entity);
  T GetById(int id);
  IEnumerable<T> GetAll();
  void Delete(int id);

}