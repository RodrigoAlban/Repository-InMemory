using System.Collections.Generic;

namespace Repository_JSON
{
  public interface IRepository<T>
  {
    void Add(T entity);
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Delete(int id);
    void Update(T entity);
  }
}
